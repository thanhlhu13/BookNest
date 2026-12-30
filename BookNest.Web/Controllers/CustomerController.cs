
using BookNest.Application.Interfaces;
using BookNest.Domain.Constants;
using BookNest.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookNest.Web.Controllers;

[Authorize(Roles = RoleConstants.Customer)]
public class CustomerController : Controller
{
    private readonly IRentalService _rentalService;

    public CustomerController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    /// <summary>
    /// Displays the customer dashboard.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Challenge();

        var dashboard = await _rentalService.GetCustomerDashboardAsync(userId);

        return View(dashboard);
    }
}
