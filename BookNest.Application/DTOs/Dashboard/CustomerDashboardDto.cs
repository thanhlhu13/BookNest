using BookNest.Application.DTOs.Rental;

namespace BookNest.Application.DTOs.Dashboard;

/// <summary>
/// Represents dashboard data for a customer.
/// </summary>
public class CustomerDashboardDto
{
    public int TotalRentals { get; set; }

    public int PendingRentals { get; set; }

    public int ActiveRentals { get; set; }

    public int CompletedRentals { get; set; }

    public int OverdueRentals { get; set; }

    public ICollection<RentalDto> RecentRentals { get; set; } =
        new List<RentalDto>();
}