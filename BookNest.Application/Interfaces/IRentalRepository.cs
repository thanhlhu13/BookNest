using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.DTOs.Rental;
using BookNest.Domain.Entities;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines data access operations for rental transactions.
/// </summary>
public interface IRentalRepository
{
    /// <summary>
    /// Gets a rental by its ID.
    /// </summary>
    Task<Rental?> GetByIdAsync(int id);

    /// <summary>
    /// Gets a rental by its ID, including its related items and customer.
    /// </summary>
    Task<Rental?> GetByIdWithDetailsAsync(int id);

    /// <summary>
    /// Gets all rentals with filtering and pagination.
    /// </summary>
    Task<(IEnumerable<Rental> Items, int TotalCount)> GetPagedAsync(RentalQueryDto query);

    /// <summary>
    /// Adds a new rental.
    /// </summary>
    Task AddAsync(Rental rental);

    /// <summary>
    /// Updates an existing rental.
    /// </summary>
    void Update(Rental rental);

    /// <summary>
    /// Saves pending changes to the database.
    /// </summary>
    Task SaveChangesAsync();

    /// <summary>
    /// Gets a rental with request items and assigned copies for update.
    /// </summary>
    Task<Rental?> GetByIdWithItemsForUpdateAsync(int id);

    Task<RentalCustomerDto?> GetCustomerByIdAsync(string userId);

    Task<IEnumerable<RentalCustomerDto>> GetCustomersByIdsAsync(IEnumerable<string> userIds);

    Task<(IEnumerable<Rental> Items, int TotalCount)> GetCustomerPagedAsync(
        string userId,
        RentalQueryDto query
    );

    /// <summary>
    /// Approves a rental and allocates available physical book copies atomically.
    /// </summary>
    Task<bool> ApproveAndAllocateAsync(int rentalId, decimal rentalFee, decimal deposit);

    /// <summary>
    /// Gets the rental containing an item for return processing.
    /// </summary>
    Task<Rental?> GetByRentalItemIdForReturnAsync(int rentalItemId);

    /// <summary>
    /// Gets dashboard statistics and recent rentals for a customer.
    /// </summary>
    Task<CustomerDashboardDto> GetCustomerDashboardAsync(string userId);

    Task<Rental?> GetByIdAndUserIdAsync(int rentalId, string userId);
}
