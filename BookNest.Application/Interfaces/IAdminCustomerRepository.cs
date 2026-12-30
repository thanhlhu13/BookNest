using BookNest.Application.DTOs.Dashboard;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines customer data access operations for administrators.
/// </summary>
public interface IAdminCustomerRepository
{
    Task<List<AdminCustomerDto>> GetCustomersAsync(string? search);

    Task<AdminCustomerDetailsDto?> GetCustomerByIdAsync(string id);

    Task<bool> LockCustomerAsync(string id);

    Task<bool> UnlockCustomerAsync(string id);
}