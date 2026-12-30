using BookNest.Application.DTOs.Common;
using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Domain.Entities;
using BookNest.Domain.Enums;

namespace BookNest.Application.Services;

/// <summary>
/// Handles rental business operations.
/// </summary>
public class RentalService : IRentalService
{
    private const int RentalDurationDays = 14;
    private const decimal RentalFeePerCopy = 20_000m;
    private const decimal DepositPerCopy = 100_000m;

    private readonly IRentalRepository _rentalRepository;
    private readonly IBookRepository _bookRepository;

    public RentalService(
        IRentalRepository rentalRepository,
        IBookCopyRepository bookCopyRepository,
        IBookRepository bookRepository
    )
    {
        _rentalRepository = rentalRepository;
        _bookRepository = bookRepository;
    }

    /// <summary>
    /// Gets a rental by ID.
    /// </summary>
    public async Task<RentalDto?> GetByIdAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdWithDetailsAsync(id);

        if (rental == null)
            return null;

        var customer = await _rentalRepository.GetCustomerByIdAsync(rental.UserId);

        return MapToDto(rental, customer);
    }

    /// <summary>
    /// Gets rentals belonging to a customer with pagination.
    /// </summary>
    public async Task<PagedResultDto<RentalDto>> GetCustomerRentalsAsync(
        string userId,
        RentalQueryDto query
    )
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var normalizedQuery = new RentalQueryDto
        {
            SearchTerm = query.SearchTerm,
            Status = query.Status,
            DeliveryMethod = query.DeliveryMethod,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };

        var (rentals, totalCount) = await _rentalRepository.GetCustomerPagedAsync(
            userId,
            normalizedQuery
        );

        var customer = await _rentalRepository.GetCustomerByIdAsync(userId);

        var items = rentals.Select(rental => MapToDto(rental, customer)).ToList();

        return new PagedResultDto<RentalDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }

    /// <summary>
    /// Gets all rentals with filtering and pagination.
    /// </summary>
    public async Task<PagedResultDto<RentalDto>> GetPagedAsync(RentalQueryDto query)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var normalizedQuery = new RentalQueryDto
        {
            SearchTerm = query.SearchTerm,
            Status = query.Status,
            DeliveryMethod = query.DeliveryMethod,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };

        var (rentals, totalCount) = await _rentalRepository.GetPagedAsync(normalizedQuery);

        var rentalList = rentals.ToList();

        var customerIds = rentalList.Select(r => r.UserId).Distinct().ToList();

        var customers = await _rentalRepository.GetCustomersByIdsAsync(customerIds);

        var customerLookup = customers.ToDictionary(c => c.UserId);

        var items = rentalList
            .Select(rental =>
            {
                customerLookup.TryGetValue(rental.UserId, out var customer);
                return MapToDto(rental, customer);
            })
            .ToList();

        return new PagedResultDto<RentalDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }

    /// <summary>
    /// Creates a new rental request for a customer.
    /// </summary>
    public async Task<(bool Success, string Message, int? RentalId)> CreateAsync(
        string userId,
        CreateRentalDto dto
    )
    {
        if (string.IsNullOrWhiteSpace(userId))
            return (false, "Invalid customer information.", null);

        if (dto == null || dto.Items == null || dto.Items.Count == 0)
            return (false, "At least one book must be selected.", null);

        if (!Enum.IsDefined(dto.DeliveryMethod))
            return (false, "Invalid delivery method.", null);

        if (
            dto.DeliveryMethod == RentalDeliveryMethod.Delivery
            && string.IsNullOrWhiteSpace(dto.DeliveryAddress)
        )
        {
            return (false, "Delivery address is required.", null);
        }

        if (dto.DeliveryAddress?.Length > 500)
            return (false, "Delivery address cannot exceed 500 characters.", null);

        if (dto.Items.Any(item => item.BookId <= 0 || item.Quantity < 1 || item.Quantity > 10))
        {
            return (false, "Invalid book or requested quantity.", null);
        }

        if (dto.Items.GroupBy(item => item.BookId).Any(group => group.Count() > 1))
            return (false, "Duplicate books are not allowed in one rental request.", null);

        var customer = await _rentalRepository.GetCustomerByIdAsync(userId);

        if (customer == null)
            return (false, "Customer does not exist.", null);

        var requestItems = new List<RentalRequestItem>();

        foreach (var item in dto.Items)
        {
            var book = await _bookRepository.GetByIdAsync(item.BookId);

            if (book == null || !book.IsActive || book.IsDeleted)
            {
                return (false, $"Book with ID {item.BookId} is unavailable.", null);
            }

            requestItems.Add(new RentalRequestItem { BookId = book.Id, Quantity = item.Quantity });
        }

        var rental = new Rental
        {
            UserId = userId,
            DeliveryMethod = dto.DeliveryMethod,
            Status = RentalStatus.Pending,
            DeliveryAddress =
                dto.DeliveryMethod == RentalDeliveryMethod.Delivery
                    ? dto.DeliveryAddress!.Trim()
                    : null,
            DeliveryFee = 0,
            RequestedAt = DateTime.UtcNow,
            RentalRequestItems = requestItems,
        };

        await _rentalRepository.AddAsync(rental);
        await _rentalRepository.SaveChangesAsync();

        return (true, "Rental request created successfully.", rental.Id);
    }

    /// <summary>
    /// Approves a rental and reserves available book copies.
    /// </summary>
    public async Task<(bool Success, string Message)> ApproveAsync(int id)
    {
        var success = await _rentalRepository.ApproveAndAllocateAsync(
            id,
            RentalFeePerCopy,
            DepositPerCopy
        );

        return success
            ? (true, "Rental approved successfully.")
            : (
                false,
                "Rental could not be approved. It may no longer be pending or there may not be enough available copies."
            );
    }

    /// <summary>
    /// Rejects a pending rental.
    /// </summary>
    public async Task<(bool Success, string Message)> RejectAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);

        if (rental == null)
            return (false, "Rental not found.");

        if (rental.Status != RentalStatus.Pending)
            return (false, "Only pending rentals can be rejected.");

        rental.Status = RentalStatus.Rejected;
        rental.UpdatedAt = DateTime.UtcNow;

        await _rentalRepository.SaveChangesAsync();

        return (true, "Rental rejected successfully.");
    }

    /// <summary>
    /// Marks an approved delivery rental as out for delivery.
    /// </summary>
    public async Task<(bool Success, string Message)> ShipAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);

        if (rental == null)
            return (false, "Rental not found.");

        if (rental.DeliveryMethod != RentalDeliveryMethod.Delivery)
            return (false, "This rental does not use delivery.");

        if (rental.Status != RentalStatus.Approved)
            return (false, "Only approved rentals can be shipped.");

        rental.Status = RentalStatus.OutForDelivery;
        rental.UpdatedAt = DateTime.UtcNow;

        await _rentalRepository.SaveChangesAsync();

        return (true, "Rental marked as out for delivery.");
    }

    /// <summary>
    /// Marks an approved store-pickup rental as ready for pickup.
    /// </summary>
    public async Task<(bool Success, string Message)> ReadyForPickupAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);

        if (rental == null)
            return (false, "Rental not found.");

        if (rental.DeliveryMethod != RentalDeliveryMethod.StorePickup)
            return (false, "This rental does not use store pickup.");

        if (rental.Status != RentalStatus.Approved)
            return (false, "Only approved rentals can be marked as ready for pickup.");

        rental.Status = RentalStatus.ReadyForPickup;
        rental.UpdatedAt = DateTime.UtcNow;

        await _rentalRepository.SaveChangesAsync();

        return (true, "Rental is ready for pickup.");
    }

    /// <summary>
    /// Confirms handover and starts the rental period.
    /// </summary>
    public async Task<(bool Success, string Message)> ConfirmHandoverAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdWithItemsForUpdateAsync(id);

        if (rental == null)
            return (false, "Rental not found.");

        var validStatus =
            rental.Status == RentalStatus.OutForDelivery
            || rental.Status == RentalStatus.ReadyForPickup;

        if (!validStatus)
            return (false, "Rental is not ready for handover.");

        if (rental.RentalItems.Count == 0)
            return (false, "No book copies have been allocated to this rental.");

        if (rental.RentalItems.Any(item => item.BookCopy.Status != BookCopyStatus.Reserved))
        {
            return (false, "One or more book copies are not reserved.");
        }

        var now = DateTime.UtcNow;

        foreach (var item in rental.RentalItems)
        {
            item.BookCopy.Status = BookCopyStatus.Rented;
            item.BookCopy.UpdatedAt = now;
        }

        rental.Status = RentalStatus.Active;
        rental.RentalStartedAt = now;
        rental.DueDate = now.AddDays(RentalDurationDays);
        rental.UpdatedAt = now;

        await _rentalRepository.SaveChangesAsync();

        return (true, "Rental handover confirmed successfully.");
    }

    /// <summary>
    /// Confirms the return of one book copy.
    /// </summary>
    public async Task<(bool Success, string Message)> ReturnItemAsync(int rentalItemId)
    {
        var rental = await _rentalRepository.GetByRentalItemIdForReturnAsync(rentalItemId);

        if (rental == null)
            return (false, "Rental item not found.");

        if (rental.Status != RentalStatus.Active)
            return (false, "Only active rentals can receive returned items.");

        var rentalItem = rental.RentalItems.FirstOrDefault(item => item.Id == rentalItemId);

        if (rentalItem == null)
            return (false, "Rental item not found.");

        if (rentalItem.ReturnedAt.HasValue)
            return (false, "This book copy has already been returned.");

        if (rentalItem.BookCopy.Status != BookCopyStatus.Rented)
            return (false, "This book copy is not currently rented.");

        var now = DateTime.UtcNow;

        rentalItem.ReturnedAt = now;
        rentalItem.BookCopy.Status = BookCopyStatus.Available;
        rentalItem.BookCopy.UpdatedAt = now;
        rental.UpdatedAt = now;

        if (rental.RentalItems.All(item => item.ReturnedAt.HasValue))
        {
            rental.Status = RentalStatus.Completed;
            rental.ReturnedAt = now;
        }

        await _rentalRepository.SaveChangesAsync();

        return (true, "Book copy returned successfully.");
    }

    /// <summary>
    /// Cancels a pending rental belonging to the specified customer.
    /// </summary>
    public async Task<(bool Success, string Message)> CancelAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return (false, "Invalid customer information.");

        var rental = await _rentalRepository.GetByIdAsync(id);

        if (rental == null)
            return (false, "Rental not found.");

        if (rental.UserId != userId)
            return (false, "You are not allowed to cancel this rental.");

        if (rental.Status != RentalStatus.Pending)
            return (false, "Only pending rentals can be cancelled.");

        rental.Status = RentalStatus.Cancelled;
        rental.UpdatedAt = DateTime.UtcNow;

        await _rentalRepository.SaveChangesAsync();

        return (true, "Rental cancelled successfully.");
    }

    /// <summary>
    /// Maps a rental entity to its DTO.
    /// </summary>
    private static RentalDto MapToDto(Rental rental, RentalCustomerDto? customer)
    {
        var rentalItems = rental
            .RentalItems.Select(item => new RentalItemDto
            {
                Id = item.Id,
                BookCopyId = item.BookCopyId,
                CopyCode = item.BookCopy.CopyCode,
                BookTitle = item.BookCopy.Book.Title,
                ISBN = item.BookCopy.Book.ISBN,
                RentalFee = item.RentalFee,
                Deposit = item.Deposit,
                ReturnedAt = item.ReturnedAt,
            })
            .ToList();

        var requestItems = rental
            .RentalRequestItems.Select(item => new RentalRequestItemDto
            {
                Id = item.Id,
                BookId = item.BookId,
                BookTitle = item.Book.Title,
                ISBN = item.Book.ISBN,
                Quantity = item.Quantity,
            })
            .ToList();

        return new RentalDto
        {
            Id = rental.Id,
            UserId = rental.UserId,
            CustomerName = customer?.FullName ?? string.Empty,
            CustomerEmail = customer?.Email ?? string.Empty,
            DeliveryMethod = rental.DeliveryMethod,
            Status = rental.Status,
            DeliveryAddress = rental.DeliveryAddress,
            DeliveryFee = rental.DeliveryFee,
            RequestedAt = rental.RequestedAt,
            ApprovedAt = rental.ApprovedAt,
            RentalStartedAt = rental.RentalStartedAt,
            DueDate = rental.DueDate,
            ReturnedAt = rental.ReturnedAt,
            UpdatedAt = rental.UpdatedAt,
            TotalRentalFee = rentalItems.Sum(item => item.RentalFee),
            TotalDeposit = rentalItems.Sum(item => item.Deposit),
            Items = rentalItems,
            RequestItems = requestItems,
        };
    }

    /// <summary>
    /// Gets dashboard data for a customer.
    /// </summary>
    public async Task<CustomerDashboardDto> GetCustomerDashboardAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("Invalid customer information.", nameof(userId));

        return await _rentalRepository.GetCustomerDashboardAsync(userId);
    }

    /// <summary>
    /// Gets a rental belonging to a specific customer.
    /// </summary>
    public async Task<RentalDto?> GetByIdAndUserIdAsync(int rentalId, string userId)
    {
        if (rentalId <= 0 || string.IsNullOrWhiteSpace(userId))
            return null;

        var rental = await _rentalRepository
            .GetByIdAndUserIdAsync(rentalId, userId);

        if (rental == null)
            return null;

        var customer = await _rentalRepository
            .GetCustomerByIdAsync(userId);

        return MapToDto(rental, customer);
    }
}
