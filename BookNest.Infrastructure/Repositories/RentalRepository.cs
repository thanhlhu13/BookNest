using System.Data;
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Domain.Entities;
using BookNest.Domain.Enums;
using BookNest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using BookNest.Application.DTOs.Dashboard;

namespace BookNest.Infrastructure.Repositories;

/// <summary>
/// Implements data access operations for rental transactions.
/// </summary>
public class RentalRepository : IRentalRepository
{
    private readonly ApplicationDbContext _context;

    public RentalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a rental by its ID.
    /// </summary>
    public async Task<Rental?> GetByIdAsync(int id)
    {
        return await _context.Rentals.FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// Gets a rental by its ID, including its related items and book copies.
    /// </summary>
    public async Task<Rental?> GetByIdWithDetailsAsync(int id)
    {
        return await _context
            .Rentals.AsNoTracking()
            .Include(r => r.RentalRequestItems)
                .ThenInclude(rri => rri.Book)
            .Include(r => r.RentalItems)
                .ThenInclude(ri => ri.BookCopy)
                    .ThenInclude(bc => bc.Book)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// Gets rentals with filtering and pagination.
    /// </summary>
    public async Task<(IEnumerable<Rental> Items, int TotalCount)> GetPagedAsync(
        RentalQueryDto query
    )
    {
        var rentalsQuery = _context
            .Rentals.AsNoTracking()
            .Include(r => r.RentalRequestItems)
                .ThenInclude(rri => rri.Book)
            .Include(r => r.RentalItems)
                .ThenInclude(ri => ri.BookCopy)
                    .ThenInclude(bc => bc.Book)
            .AsQueryable();

        // Search by customer name or email.
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var searchTerm = query.SearchTerm.Trim();

            rentalsQuery = rentalsQuery.Where(r =>
                _context.Users.Any(u =>
                    u.Id == r.UserId
                    && (
                        (u.FullName != null && u.FullName.Contains(searchTerm))
                        || (u.Email != null && u.Email.Contains(searchTerm))
                    )
                )
            );
        }

        // Filter by rental status.
        if (query.Status.HasValue)
        {
            rentalsQuery = rentalsQuery.Where(r => r.Status == query.Status.Value);
        }

        // Filter by delivery method.
        if (query.DeliveryMethod.HasValue)
        {
            rentalsQuery = rentalsQuery.Where(r => r.DeliveryMethod == query.DeliveryMethod.Value);
        }

        var totalCount = await rentalsQuery.CountAsync();

        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await rentalsQuery
            .OrderByDescending(r => r.RequestedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// Gets rentals belonging to a specific customer with filtering and pagination.
    /// </summary>
    public async Task<(IEnumerable<Rental> Items, int TotalCount)> GetCustomerPagedAsync(
        string userId,
        RentalQueryDto query
    )
    {
        var rentalsQuery = _context
            .Rentals.AsNoTracking()
            .Where(r => r.UserId == userId)
            .Include(r => r.RentalRequestItems)
                .ThenInclude(rri => rri.Book)
            .Include(r => r.RentalItems)
                .ThenInclude(ri => ri.BookCopy)
                    .ThenInclude(bc => bc.Book)
            .AsQueryable();

        if (query.Status.HasValue)
        {
            rentalsQuery = rentalsQuery.Where(r => r.Status == query.Status.Value);
        }

        if (query.DeliveryMethod.HasValue)
        {
            rentalsQuery = rentalsQuery.Where(r => r.DeliveryMethod == query.DeliveryMethod.Value);
        }

        var totalCount = await rentalsQuery.CountAsync();

        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await rentalsQuery
            .OrderByDescending(r => r.RequestedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// Adds a new rental.
    /// </summary>
    public async Task AddAsync(Rental rental)
    {
        await _context.Rentals.AddAsync(rental);
    }

    /// <summary>
    /// Updates an existing rental.
    /// </summary>
    public void Update(Rental rental)
    {
        _context.Rentals.Update(rental);
    }

    /// <summary>
    /// Saves pending changes to the database.
    /// </summary>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Gets a rental with request items and assigned copies for update.
    /// </summary>
    public async Task<Rental?> GetByIdWithItemsForUpdateAsync(int id)
    {
        return await _context
            .Rentals.Include(r => r.RentalRequestItems)
                .ThenInclude(rri => rri.Book)
            .Include(r => r.RentalItems)
                .ThenInclude(ri => ri.BookCopy)
                    .ThenInclude(bc => bc.Book)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// Gets customer information by user ID.
    /// </summary>
    public async Task<RentalCustomerDto?> GetCustomerByIdAsync(string userId)
    {
        return await _context
            .Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new RentalCustomerDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
            })
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Gets customer information for multiple user IDs.
    /// </summary>
    public async Task<IEnumerable<RentalCustomerDto>> GetCustomersByIdsAsync(
        IEnumerable<string> userIds
    )
    {
        var ids = userIds.Distinct().ToList();

        if (ids.Count == 0)
        {
            return Enumerable.Empty<RentalCustomerDto>();
        }

        return await _context
            .Users.AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .Select(u => new RentalCustomerDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
            })
            .ToListAsync();
    }

    /// <summary>
    /// Approves a rental and allocates available physical book copies atomically.
    /// </summary>
    public async Task<bool> ApproveAndAllocateAsync(
        int rentalId,
        decimal rentalFee,
        decimal deposit
    )
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable
        );

        try
        {
            var rental = await _context
                .Rentals.Include(r => r.RentalRequestItems)
                    .ThenInclude(rri => rri.Book)
                .Include(r => r.RentalItems)
                .FirstOrDefaultAsync(r => r.Id == rentalId);

            if (rental == null || rental.Status != RentalStatus.Pending)
            {
                await transaction.RollbackAsync();
                return false;
            }

            if (rental.RentalRequestItems.Count == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Revalidate requested books before allocation.
            if (
                rental.RentalRequestItems.Any(item =>
                    item.Book == null || !item.Book.IsActive || item.Book.IsDeleted
                )
            )
            {
                await transaction.RollbackAsync();
                return false;
            }

            var allocatedItems = new List<RentalItem>();

            // Process books in a consistent order.
            foreach (var requestItem in rental.RentalRequestItems.OrderBy(x => x.BookId))
            {
                var availableCopies = await _context
                    .BookCopies.Where(bc =>
                        bc.BookId == requestItem.BookId && bc.Status == BookCopyStatus.Available
                    )
                    .OrderBy(bc => bc.Id)
                    .Take(requestItem.Quantity)
                    .ToListAsync();

                if (availableCopies.Count < requestItem.Quantity)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                foreach (var copy in availableCopies)
                {
                    copy.Status = BookCopyStatus.Reserved;
                    copy.UpdatedAt = DateTime.UtcNow;

                    allocatedItems.Add(
                        new RentalItem
                        {
                            RentalId = rental.Id,
                            BookCopyId = copy.Id,
                            RentalFee = rentalFee,
                            Deposit = deposit,
                        }
                    );
                }
            }

            foreach (var item in allocatedItems)
            {
                rental.RentalItems.Add(item);
            }

            var now = DateTime.UtcNow;

            rental.Status = RentalStatus.Approved;
            rental.ApprovedAt = now;
            rental.UpdatedAt = now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Gets the rental containing an item for return processing.
    /// </summary>
    public async Task<Rental?> GetByRentalItemIdForReturnAsync(int rentalItemId)
    {
        return await _context
            .Rentals.Include(r => r.RentalItems)
                .ThenInclude(ri => ri.BookCopy)
                    .ThenInclude(bc => bc.Book)
            .FirstOrDefaultAsync(r => r.RentalItems.Any(ri => ri.Id == rentalItemId));
    }

    /// <summary>
    /// Gets dashboard statistics and recent rentals for a customer.
    /// </summary>
    public async Task<CustomerDashboardDto> GetCustomerDashboardAsync(string userId)
    {
        var now = DateTime.UtcNow;

        var rentalsQuery = _context.Rentals
            .AsNoTracking()
            .Where(r => r.UserId == userId);

        var totalRentals = await rentalsQuery.CountAsync();

        var pendingRentals = await rentalsQuery.CountAsync(
            r => r.Status == RentalStatus.Pending
        );

        var activeRentals = await rentalsQuery.CountAsync(
            r => r.Status == RentalStatus.Active
        );

        var completedRentals = await rentalsQuery.CountAsync(
            r => r.Status == RentalStatus.Completed
        );

        var overdueRentals = await rentalsQuery.CountAsync(
            r => r.Status == RentalStatus.Active
                && r.DueDate.HasValue
                && r.DueDate.Value < now
        );

        var recentRentals = await rentalsQuery
            .OrderByDescending(r => r.RequestedAt)
            .Take(5)
            .Select(r => r.Id)
            .ToListAsync();

        var recentRentalDetails = await _context.Rentals
            .AsNoTracking()
            .Where(r => recentRentals.Contains(r.Id))
            .Include(r => r.RentalRequestItems)
                .ThenInclude(rri => rri.Book)
            .Include(r => r.RentalItems)
                .ThenInclude(ri => ri.BookCopy)
                    .ThenInclude(bc => bc.Book)
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync();

        return new CustomerDashboardDto
        {
            TotalRentals = totalRentals,
            PendingRentals = pendingRentals,
            ActiveRentals = activeRentals,
            CompletedRentals = completedRentals,
            OverdueRentals = overdueRentals,
            RecentRentals = recentRentalDetails.Select(r => new RentalDto
            {
                Id = r.Id,
                UserId = r.UserId,
                DeliveryMethod = r.DeliveryMethod,
                Status = r.Status,
                DeliveryAddress = r.DeliveryAddress,
                DeliveryFee = r.DeliveryFee,
                RequestedAt = r.RequestedAt,
                ApprovedAt = r.ApprovedAt,
                RentalStartedAt = r.RentalStartedAt,
                DueDate = r.DueDate,
                ReturnedAt = r.ReturnedAt,
                UpdatedAt = r.UpdatedAt,
                TotalRentalFee = r.RentalItems.Sum(ri => ri.RentalFee),
                TotalDeposit = r.RentalItems.Sum(ri => ri.Deposit),
                RequestItems = r.RentalRequestItems.Select(rri => new RentalRequestItemDto
                {
                    Id = rri.Id,
                    BookId = rri.BookId,
                    BookTitle = rri.Book.Title,
                    ISBN = rri.Book.ISBN,
                    Quantity = rri.Quantity
                }).ToList(),
                Items = r.RentalItems.Select(ri => new RentalItemDto
                {
                    Id = ri.Id,
                    BookCopyId = ri.BookCopyId,
                    CopyCode = ri.BookCopy.CopyCode,
                    BookTitle = ri.BookCopy.Book.Title,
                    ISBN = ri.BookCopy.Book.ISBN,
                    RentalFee = ri.RentalFee,
                    Deposit = ri.Deposit,
                    ReturnedAt = ri.ReturnedAt
                }).ToList()
            }).ToList()
        };
    }

    /// <summary>
    /// Gets a rental by ID and customer ID.
    /// </summary>
    public async Task<Rental?> GetByIdAndUserIdAsync(int rentalId, string userId)
    {
        return await _context.Rentals
            .Include(x => x.RentalItems)
                .ThenInclude(x => x.BookCopy)
                    .ThenInclude(x => x.Book)
            .Include(x => x.RentalRequestItems)
                .ThenInclude(x => x.Book)
            .FirstOrDefaultAsync(x =>
                x.Id == rentalId &&
                x.UserId == userId);
    }
}
