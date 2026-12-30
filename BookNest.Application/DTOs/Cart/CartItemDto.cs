
namespace BookNest.Application.DTOs.Cart;

/// <summary>
/// Represents an item in a rental cart.
/// </summary>
public class CartItemDto
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public string? CoverImageUrl { get; set; }

    public int Quantity { get; set; }

    public int AvailableCopies { get; set; }
}
