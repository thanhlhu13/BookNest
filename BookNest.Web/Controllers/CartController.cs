
using BookNest.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Web.Controllers;

/// <summary>
/// Handles customer shopping cart operations.
/// </summary>
[Authorize(Roles = "Customer")]
public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Displays the current customer's cart.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var cart = await _cartService.GetCartAsync(userId);
        return View(cart);
    }

    /// <summary>
    /// Adds a book to the cart.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId, int quantity = 1)
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        await _cartService.AddItemAsync(userId, bookId, quantity);

        TempData["SuccessMessage"] = "Book added to cart successfully.";

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Updates a cart item's quantity.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int bookId, int quantity)
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        await _cartService.UpdateQuantityAsync(userId, bookId, quantity);

        TempData["SuccessMessage"] = "Cart quantity updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Removes an item from the cart.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int bookId)
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        await _cartService.RemoveItemAsync(userId, bookId);

        TempData["SuccessMessage"] = "Book removed from cart successfully.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Clears the current customer's cart.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        await _cartService.ClearCartAsync(userId);

        return RedirectToAction(nameof(Index));
    }
}
