
using BookNest.Application.DTOs.Rental;

namespace BookNest.Application.DTOs.Dashboard;

/// <summary>
/// Contains detailed customer account information and rental history.
/// </summary>
public class AdminCustomerDetailsDto
{
    public string Id { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }

    public int TotalRentals { get; set; }
    public int PendingRentals { get; set; }
    public int ActiveRentals { get; set; }
    public int CompletedRentals { get; set; }
    public int OverdueRentals { get; set; }
    public bool IsLockedOut { get; set; }

    public ICollection<RentalDto> RentalHistory { get; set; }
        = new List<RentalDto>();
}
