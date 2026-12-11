namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents customer information associated with a rental.
/// </summary>
public class RentalCustomerDto
{
    public string UserId { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
