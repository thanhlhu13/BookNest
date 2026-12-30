
using BookNest.Application.Interfaces;
using BookNest.Domain.Entities;
using BookNest.Domain.Enums;
using BookNest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Infrastructure.Repositories;

/// <summary>
/// Provides data access operations for rental carts.
/// </summary>
public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public CartRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetByUserIdAsync(string userId)
    {
        return await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Cart?> GetByIdWithItemsAsync(int cartId)
    {
        return await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.Id == cartId);
    }

    /// <summary>
    /// Gets an existing cart with its items or creates a new cart.
    /// </summary>
    public async Task<Cart> GetOrCreateAsync(string userId)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart != null)
            return cart;

        cart = new Cart
        {
            UserId = userId
        };

        await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();

        return cart;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Gets the number of available copies of a book.
    /// </summary>
    public async Task<int> GetAvailableCopiesCountAsync(int bookId)
    {
        return await _context.BookCopies
            .CountAsync(x =>
                x.BookId == bookId &&
                x.Status == BookCopyStatus.Available);
    }
}
