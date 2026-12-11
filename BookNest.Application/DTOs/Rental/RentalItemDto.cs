namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents a book copy included in a rental.
/// </summary>
public class RentalItemDto
{
    public int Id { get; set; }

    public int BookCopyId { get; set; }

    public string CopyCode { get; set; } = string.Empty;

    public string BookTitle { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public decimal RentalFee { get; set; }

    public decimal Deposit { get; set; }

    public DateTime? ReturnedAt { get; set; }
}
