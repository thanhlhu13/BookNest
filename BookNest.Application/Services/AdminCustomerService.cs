
using BookNest.Application.DTOs.Common;
using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Domain.Enums;

namespace BookNest.Application.Services.Dashboard;

/// <summary>
/// Handles customer management operations for administrators.
/// </summary>
public class AdminCustomerService : IAdminCustomerService
{
    private readonly IAdminCustomerRepository _repository;
    private readonly IRentalService _rentalService;

    public AdminCustomerService(
        IAdminCustomerRepository repository,
        IRentalService rentalService)
    {
        _repository = repository;
        _rentalService = rentalService;
    }

    /// <summary>
    /// Gets customers with optional search criteria.
    /// </summary>
    public async Task<List<AdminCustomerDto>> GetCustomersAsync(string? search)
    {
        return await _repository.GetCustomersAsync(search);
    }

    /// <summary>
    /// Gets customer details, rental history and statistics.
    /// </summary>
    public async Task<AdminCustomerDetailsDto?> GetCustomerByIdAsync(string id)
    {
        var customer = await _repository.GetCustomerByIdAsync(id);

        if (customer == null)
        {
            return null;
        }

        var rentalResult = await _rentalService.GetCustomerRentalsAsync(
            id,
            new RentalQueryDto
            {
                PageNumber = 1,
                PageSize = 100
            });

        var rentals = rentalResult.Items.ToList();

        customer.RentalHistory = rentals;

        customer.TotalRentals = rentals.Count;

        customer.PendingRentals = rentals.Count(r =>
            r.Status == RentalStatus.Pending);

        customer.ActiveRentals = rentals.Count(r =>
            r.Status == RentalStatus.Active);

        customer.CompletedRentals = rentals.Count(r =>
            r.Status == RentalStatus.Completed);

        customer.OverdueRentals = rentals.Count(r =>
            r.Status == RentalStatus.Active &&
            r.DueDate.HasValue &&
            r.DueDate.Value < DateTime.UtcNow);

        return customer;
    }

    /// <summary>
    /// Locks a customer account.
    /// </summary>
    public async Task<bool> LockCustomerAsync(string id)
    {
        return await _repository.LockCustomerAsync(id);
    }

    /// <summary>
    /// Unlocks a customer account.
    /// </summary>
    public async Task<bool> UnlockCustomerAsync(string id)
    {
        return await _repository.UnlockCustomerAsync(id);
    }
}
