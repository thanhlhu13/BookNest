
using BookNest.Application.DTOs.Cart;
using BookNest.Application.Interfaces;
using BookNest.Domain.Enums;

namespace BookNest.Application.Services;

/// <summary>
/// Handles rental cart business operations.
/// </summary>
public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IBookRepository _bookRepository;

    public CartService(
        ICartRepository cartRepository,
        IBookRepository bookRepository)
    {
        _cartRepository = cartRepository;
        _bookRepository = bookRepository;
    }

    /// <summary>
    /// Gets the customer's rental cart.
    /// </summary>
    public async Task<CartDto> GetCartAsync(string userId)
    {
        ValidateUserId(userId);

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart == null)
            return new CartDto();

        var items = new List<CartItemDto>();

        foreach (var item in cart.Items)
        {
            var availableCopies = await _cartRepository
                .GetAvailableCopiesCountAsync(item.BookId);

            items.Add(new CartItemDto
            {
                Id = item.Id,
                BookId = item.BookId,
                Title = item.Book.Title,
                Quantity = item.Quantity,
                CoverImageUrl = item.Book.CoverImageUrl,
                AvailableCopies = availableCopies
            });
        }

        return new CartDto
        {
            Id = cart.Id,
            TotalItems = items.Sum(i => i.Quantity),
            Items = items
        };
    }

    /// <summary>
    /// Adds a book to the customer's rental cart.
    /// </summary>
    public async Task AddItemAsync(
        string userId,
        int bookId,
        int quantity = 1)
    {
        ValidateUserId(userId);

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var book = await _bookRepository.GetByIdAsync(bookId);

        if (book == null || !book.IsActive)
            throw new InvalidOperationException("Book is not available.");

        var cart = await _cartRepository.GetOrCreateAsync(userId);

        var existingItem = cart.Items.FirstOrDefault(
            i => i.BookId == bookId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            cart.Items.Add(new Domain.Entities.CartItem
            {
                BookId = bookId,
                Quantity = quantity
            });
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Updates the quantity of a book in the cart.
    /// </summary>
    public async Task UpdateQuantityAsync(
        string userId,
        int bookId,
        int quantity)
    {
        ValidateUserId(userId);

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        var item = cart?.Items.FirstOrDefault(i => i.BookId == bookId);

        if (item == null)
            throw new InvalidOperationException("Cart item was not found.");

        item.Quantity = quantity;
        item.UpdatedAt = DateTime.UtcNow;
        cart!.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Removes a book from the cart.
    /// </summary>
    public async Task RemoveItemAsync(string userId, int bookId)
    {
        ValidateUserId(userId);

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        var item = cart?.Items.FirstOrDefault(i => i.BookId == bookId);

        if (item == null)
            return;

        cart!.Items.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Clears all items from the customer's cart.
    /// </summary>
    public async Task ClearCartAsync(string userId)
    {
        ValidateUserId(userId);

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart == null)
            return;

        cart.Items.Clear();
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Gets the total quantity of books in the cart.
    /// </summary>
    public async Task<int> GetCartCountAsync(string userId)
    {
        ValidateUserId(userId);

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        return cart?.Items.Sum(i => i.Quantity) ?? 0;
    }

    private static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("Invalid customer information.");
    }
}
