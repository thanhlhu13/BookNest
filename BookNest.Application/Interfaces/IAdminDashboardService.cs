using BookNest.Application.DTOs.Dashboard;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines admin dashboard business operations.
/// </summary>
public interface IAdminDashboardService
{
    /// <summary>
    /// Gets summary statistics for the admin dashboard.
    /// </summary>
    Task<AdminDashboardDto> GetSummaryAsync();
}