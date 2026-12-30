
using BookNest.Application.DTOs.Book;
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookNest.Web.Controllers;

/// <summary>
/// Handles rental requests and rental history for customers.
/// </summary>
public class RentalController : Controller
{
    private readonly IRentalService _rentalService;
    private readonly IBookService _bookService;
    private readonly ICartService _cartService;

    public RentalController(
        IRentalService rentalService,
        IBookService bookService,
        ICartService cartService)
    {
        _rentalService = rentalService;
        _bookService = bookService;
        _cartService = cartService;
    }


    /// <summary>
    /// Displays the rental creation form using the customer's cart.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var cart = await _cartService.GetCartAsync(userId);

        if (cart.Items == null || !cart.Items.Any())
        {
            TempData["ErrorMessage"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var dto = new CreateRentalDto
        {
            Items = cart.Items.Select(item => new CreateRentalItemDto
            {
                BookId = item.BookId,
                Quantity = item.Quantity
            }).ToList()
        };

        ViewBag.Cart = cart;

        return View(dto);
    }

    /// <summary>
    /// Creates a new rental request.
    /// </summary>
    [Authorize(Roles = RoleConstants.Customer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRentalDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        // Reload cart data for the view when validation fails.
        if (!ModelState.IsValid)
        {
            ViewBag.Cart = await _cartService.GetCartAsync(userId);
            return View(dto);
        }

        var result = await _rentalService.CreateAsync(userId, dto);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);

            // Keep the cart unchanged when rental creation fails.
            ViewBag.Cart = await _cartService.GetCartAsync(userId);

            return View(dto);
        }

        // Clear cart only after rental creation succeeds.
        await _cartService.ClearCartAsync(userId);

        TempData["SuccessMessage"] = "Rental request created successfully.";

        return RedirectToAction("Details", new { id = result.RentalId });
    }


    /// <summary>
    /// Displays the rental history of the current customer.
    /// </summary>
    [Authorize(Roles = RoleConstants.Customer)]
    [HttpGet]
    public async Task<IActionResult> MyRentals(RentalQueryDto query)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var result = await _rentalService.GetCustomerRentalsAsync(
            userId,
            query);

        ViewBag.Query = query;

        return View(result);
    }

    /// <summary>
    /// Displays details of a rental belonging to the current customer.
    /// </summary>
    [Authorize(Roles = RoleConstants.Customer)]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var rental = await _rentalService.GetByIdAndUserIdAsync(id, userId);

        if (rental == null)
            return NotFound();

        return View(rental);
    }

    /// <summary>
    /// Cancels a pending rental request.
    /// </summary>
    /// <summary>
    /// Cancels a pending rental belonging to the current customer.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = RoleConstants.Customer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var rental = await _rentalService.GetByIdAndUserIdAsync(id, userId);

        if (rental == null)
            return NotFound();

        var result = await _rentalService.CancelAsync(id, userId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Message;

        return RedirectToAction(nameof(MyRentals));
    }

    /// <summary>
    /// Loads active, non-deleted books for the rental request form.
    /// </summary>
    private async Task LoadBooksAsync()
    {
        var query = new BookQueryDto
        {
            PageNumber = 1,
            PageSize = 100
        };

        var result = await _bookService.GetPagedAsync(query);

        ViewBag.Books = result.Items
            .Where(book => book.IsActive && !book.IsDeleted)
            .OrderBy(book => book.Title)
            .ToList();
    }
}
