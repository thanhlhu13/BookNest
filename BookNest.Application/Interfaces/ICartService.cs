
using BookNest.Application.DTOs.Cart;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines rental cart business operations.
/// </summary>
public interface ICartService
{
    Task<CartDto> GetCartAsync(string userId);

    Task AddItemAsync(string userId, int bookId, int quantity = 1);

    Task UpdateQuantityAsync(string userId, int bookId, int quantity);

    Task RemoveItemAsync(string userId, int bookId);

    Task ClearCartAsync(string userId);

    Task<int> GetCartCountAsync(string userId);
}
