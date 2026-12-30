using BookNest.Application.DTOs.Dashboard;

namespace BookNest.Application.Interfaces.Repositories;

/// <summary>
/// Defines data access operations for the admin dashboard.
/// </summary>
public interface IAdminDashboardRepository
{
    /// <summary>
    /// Gets summary statistics for the admin dashboard.
    /// </summary>
    Task<AdminDashboardDto> GetSummaryAsync();
}