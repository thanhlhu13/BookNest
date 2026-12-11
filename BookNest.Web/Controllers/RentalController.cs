
using System.Security.Claims;
using BookNest.Application.DTOs.Book;
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Web.Controllers;

/// <summary>
/// Handles rental requests and rental history for customers.
/// </summary>
[Authorize(Roles = RoleConstants.Customer)]
public class RentalController : Controller
{
    private readonly IRentalService _rentalService;
    private readonly IBookService _bookService;

    public RentalController(
        IRentalService rentalService,
        IBookService bookService)
    {
        _rentalService = rentalService;
        _bookService = bookService;
    }

    /// <summary>
    /// Displays the available books for customers.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(BookQueryDto query)
    {
        var result = await _bookService.GetPagedAsync(query);

        ViewBag.Query = query;

        return View(result);
    }

    /// <summary>
    /// Displays the rental request form.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadBooksAsync();

        return View(new CreateRentalDto());
    }

    /// <summary>
    /// Creates a new rental request.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRentalDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadBooksAsync();
            return View(dto);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var result = await _rentalService.CreateAsync(userId, dto);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);

            await LoadBooksAsync();

            return View(dto);
        }

        TempData["SuccessMessage"] = result.Message;

        return RedirectToAction(
            nameof(Details),
            new { id = result.RentalId });
    }

    /// <summary>
    /// Displays the rental history of the current customer.
    /// </summary>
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
    /// Displays rental details belonging to the current customer.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var rental = await _rentalService.GetByIdAsync(id);

        if (rental is null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId) || rental.UserId != userId)
        {
            return Forbid();
        }

        return View(rental);
    }

    /// <summary>
    /// Cancels a pending rental request.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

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
