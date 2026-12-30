using BookNest.Application.Interfaces;
using BookNest.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Web.Controllers;

/// <summary>
/// Handles customer management pages for administrators.
/// </summary>
[Authorize(Roles = RoleConstants.Admin)]
public class AdminCustomerController : Controller
{
    private readonly IAdminCustomerService _customerService;

    public AdminCustomerController(IAdminCustomerService customerService)
    {
        _customerService = customerService;
    }

    /// <summary>
    /// Displays the customer list.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var customers = await _customerService.GetCustomersAsync(search);

        ViewBag.Search = search;

        return View(customers);
    }

    /// <summary>
    /// Displays customer account details.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var customer = await _customerService.GetCustomerByIdAsync(id);

        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    /// <summary>
    /// Locks a customer account.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lock(string id)
    {
        var result = await _customerService.LockCustomerAsync(id);

        TempData[result ? "Success" : "Error"] = result
            ? "Customer account has been locked."
            : "Unable to lock customer account.";

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Unlocks a customer account.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(string id)
    {
        var result = await _customerService.UnlockCustomerAsync(id);

        TempData[result ? "Success" : "Error"] = result
            ? "Customer account has been unlocked."
            : "Unable to unlock customer account.";

        return RedirectToAction(nameof(Details), new { id });
    }
}