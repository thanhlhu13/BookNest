
namespace BookNest.Domain.Entities;

/// <summary>
/// Represents a book and its quantity in a rental cart.
/// </summary>
public class CartItem
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public Cart Cart { get; set; } = null!;

    public Book Book { get; set; } = null!;
}
