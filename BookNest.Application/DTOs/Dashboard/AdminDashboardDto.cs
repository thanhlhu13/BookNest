using BookNest.Application.DTOs.Rental;

namespace BookNest.Application.DTOs.Dashboard;

/// <summary>
/// Contains summary statistics for the admin dashboard.
/// </summary>
public class AdminDashboardDto
{
    public int TotalBooks { get; set; }
    public int TotalBookCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int ActiveRentals { get; set; }
    public int PendingRentals { get; set; }
    public int TotalCustomers { get; set; }

    public ICollection<RentalDto> RecentRentals { get; set; }
        = new List<RentalDto>();
}