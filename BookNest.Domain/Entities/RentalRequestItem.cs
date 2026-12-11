namespace BookNest.Domain.Entities;

/// <summary>
/// Represents a book and quantity requested in a rental request.
/// </summary>
public class RentalRequestItem
{
    public int Id { get; set; }

    public int RentalId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public Rental Rental { get; set; } = null!;

    public Book Book { get; set; } = null!;
}
