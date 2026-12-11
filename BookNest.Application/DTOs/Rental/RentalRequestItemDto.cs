namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents a book requested by a customer before copy allocation.
/// </summary>
public class RentalRequestItemDto
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public string BookTitle { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public int Quantity { get; set; }
}
