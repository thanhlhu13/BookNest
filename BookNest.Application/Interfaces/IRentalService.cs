using BookNest.Application.DTOs.Common;
using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.DTOs.Rental;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines business operations for rental management.
/// </summary>
public interface IRentalService
{
    /// <summary>
    /// Gets a rental by its ID.
    /// </summary>
    Task<RentalDto?> GetByIdAsync(int id);

    /// <summary>
    /// Gets rentals belonging to a specific customer.
    /// </summary>
    Task<PagedResultDto<RentalDto>> GetCustomerRentalsAsync(string userId, RentalQueryDto query);

    /// <summary>
    /// Gets all rentals with filtering and pagination.
    /// </summary>
    Task<PagedResultDto<RentalDto>> GetPagedAsync(RentalQueryDto query);

    /// <summary>
    /// Creates a new rental request for a customer.
    /// </summary>
    Task<(bool Success, string Message, int? RentalId)> CreateAsync(
        string userId,
        CreateRentalDto dto
    );

    /// <summary>
    /// Approves a pending rental request.
    /// </summary>
    Task<(bool Success, string Message)> ApproveAsync(int id);

    /// <summary>
    /// Rejects a pending rental request.
    /// </summary>
    Task<(bool Success, string Message)> RejectAsync(int id);

    /// <summary>
    /// Marks a rental as out for delivery.
    /// </summary>
    Task<(bool Success, string Message)> ShipAsync(int id);

    /// <summary>
    /// Marks a rental as ready for store pickup.
    /// </summary>
    Task<(bool Success, string Message)> ReadyForPickupAsync(int id);

    /// <summary>
    /// Confirms that the customer has received the rented books.
    /// </summary>
    Task<(bool Success, string Message)> ConfirmHandoverAsync(int id);

    /// <summary>
    /// Confirms the return of an individual book copy.
    /// </summary>
    Task<(bool Success, string Message)> ReturnItemAsync(int rentalItemId);

    /// <summary>
    /// Cancels a pending rental request.
    /// </summary>
    Task<(bool Success, string Message)> CancelAsync(int id, string userId);

    /// <summary>
    /// Gets dashboard data for a customer.
    /// </summary>
    Task<CustomerDashboardDto> GetCustomerDashboardAsync(string userId);

    Task<RentalDto?> GetByIdAndUserIdAsync(int rentalId, string userId);
}
