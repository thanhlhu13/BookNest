using BookNest.Application.DTOs.Dashboard;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines customer management operations for administrators.
/// </summary>
public interface IAdminCustomerService
{
    Task<List<AdminCustomerDto>> GetCustomersAsync(string? search);

    Task<AdminCustomerDetailsDto?> GetCustomerByIdAsync(string id);

    Task<bool> LockCustomerAsync(string id);

    Task<bool> UnlockCustomerAsync(string id);
}