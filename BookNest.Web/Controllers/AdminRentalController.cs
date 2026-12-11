
using BookNest.Application.DTOs.Rental;
using BookNest.Application.Interfaces;
using BookNest.Domain.Constants;
using BookNest.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Web.Controllers;

/// <summary>
/// Handles rental management requests for administrators.
/// </summary>
[Authorize(Roles = RoleConstants.Admin)]
public class AdminRentalController : Controller
{
    private readonly IRentalService _rentalService;
    private readonly IBookCopyService _bookCopyService;

    public AdminRentalController(
        IRentalService rentalService,
        IBookCopyService bookCopyService)
    {
        _rentalService = rentalService;
        _bookCopyService = bookCopyService;
    }

    /// <summary>
    /// Displays rental requests with filtering and pagination.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(RentalQueryDto query)
    {
        var result = await _rentalService.GetPagedAsync(query);

        ViewBag.Query = query;

        return View(result);
    }

    /// <summary>
    /// Displays rental details and available stock for requested books.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var rental = await _rentalService.GetByIdAsync(id);

        if (rental is null)
        {
            return NotFound();
        }

        var stockByBookId = new Dictionary<int, int>();

        foreach (var requestItem in rental.RequestItems)
        {
            if (stockByBookId.ContainsKey(requestItem.BookId))
            {
                continue;
            }

            var copies = await _bookCopyService.GetByBookIdAsync(
                requestItem.BookId);

            var debugInfo = copies.Select(copy => new
            {
                copy.Id,
                copy.BookId,
                copy.CopyCode,
                copy.Status
            }).ToList();

            System.Diagnostics.Debug.WriteLine(
                $"BookId: {requestItem.BookId}, Copies: {debugInfo.Count}");

            foreach (var copy in debugInfo)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"CopyId: {copy.Id}, Code: {copy.CopyCode}, Status: {copy.Status}");
            }
            System.Diagnostics.Debug.WriteLine(
    $"Stock Dictionary: {string.Join(", ", stockByBookId.Select(x => $"{x.Key}={x.Value}"))}");

            var availableCount = copies.Count(
                copy => copy.Status == BookCopyStatus.Available);

            stockByBookId[requestItem.BookId] = availableCount;
        }

        ViewBag.AvailableStock = stockByBookId;

        return View(rental);
    }

    /// <summary>
    /// Approves a pending rental and allocates available book copies.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _rentalService.ApproveAsync(id);

        SetResultMessage(result.Success, result.Message);

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Rejects a pending rental request.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var result = await _rentalService.RejectAsync(id);

        SetResultMessage(result.Success, result.Message);

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Marks an approved delivery rental as shipped.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ship(int id)
    {
        var result = await _rentalService.ShipAsync(id);

        SetResultMessage(result.Success, result.Message);

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Marks an approved store-pickup rental as ready for pickup.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReadyForPickup(int id)
    {
        var result = await _rentalService.ReadyForPickupAsync(id);

        SetResultMessage(result.Success, result.Message);

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Confirms that the rental items have been handed over to the customer.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmHandover(int id)
    {
        var result = await _rentalService.ConfirmHandoverAsync(id);

        SetResultMessage(result.Success, result.Message);

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Confirms the return of an individual rental item.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnItem(int rentalId, int rentalItemId)
    {
        var result = await _rentalService.ReturnItemAsync(rentalItemId);

        SetResultMessage(result.Success, result.Message);

        return RedirectToAction(nameof(Details), new { id = rentalId });
    }

    /// <summary>
    /// Stores a success or error message for the next request.
    /// </summary>
    private void SetResultMessage(bool success, string message)
    {
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
    }
}
