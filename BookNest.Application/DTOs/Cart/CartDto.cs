
namespace BookNest.Application.DTOs.Cart;

/// <summary>
/// Represents a customer's rental cart.
/// </summary>
public class CartDto
{
    public int Id { get; set; }

    public int TotalItems { get; set; }

    public ICollection<CartItemDto> Items { get; set; } = new List<CartItemDto>();
}
