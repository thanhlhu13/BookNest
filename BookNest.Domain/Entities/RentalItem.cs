namespace BookNest.Domain.Entities;

/// <summary>
/// Represents an individual book copy included in a rental.
/// </summary>
public class RentalItem
{
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the rental ID.
    /// </summary>
    public int RentalId { get; set; }

    /// <summary>
    /// Gets or sets the rented book copy ID.
    /// </summary>
    public int BookCopyId { get; set; }

    /// <summary>
    /// Gets or sets the rental fee for this book copy.
    /// </summary>
    public decimal RentalFee { get; set; }

    /// <summary>
    /// Gets or sets the deposit amount for this book copy.
    /// </summary>
    public decimal Deposit { get; set; }

    /// <summary>
    /// Gets or sets the date when the book copy was returned.
    /// </summary>
    public DateTime? ReturnedAt { get; set; }

    /// <summary>
    /// Gets or sets the rental associated with this item.
    /// </summary>
    public Rental Rental { get; set; } = null!;

    /// <summary>
    /// Gets or sets the physical book copy associated with this item.
    /// </summary>
    public BookCopy BookCopy { get; set; } = null!;
}
