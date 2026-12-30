
using BookNest.Domain.Entities;

namespace BookNest.Application.Interfaces;

/// <summary>
/// Defines data access operations for rental carts.
/// </summary>
public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(string userId);

    Task<Cart?> GetByIdWithItemsAsync(int cartId);

    Task<Cart> GetOrCreateAsync(string userId);

    Task SaveChangesAsync();

    /// <summary>
    /// Gets the number of available copies of a book.
    /// </summary>
    Task<int> GetAvailableCopiesCountAsync(int bookId);
}
