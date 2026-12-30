using BookNest.Application.DTOs.Dashboard;
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Application.Interfaces.Repositories;

namespace BookNest.Application.Services.Dashboard;

/// <summary>
/// Handles admin dashboard operations.
/// </summary>
public class AdminDashboardService : IAdminDashboardService
{
    private readonly IAdminDashboardRepository _repository;
    private readonly IRentalService _rentalService;

    public AdminDashboardService(
        IAdminDashboardRepository repository,
        IRentalService rentalService)
    {
        _repository = repository;
        _rentalService = rentalService;
    }

    /// <summary>
    /// Gets summary statistics and recent rental requests.
    /// </summary>
    public async Task<AdminDashboardDto> GetSummaryAsync()
    {
        var dashboard = await _repository.GetSummaryAsync();

        var rentalResult = await _rentalService.GetPagedAsync(
            new RentalQueryDto
            {
                PageNumber = 1,
                PageSize = 5
            });

        dashboard.RecentRentals = rentalResult.Items.ToList();

        return dashboard;
    }
}