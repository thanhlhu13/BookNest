
using BookNest.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookNest.Web.ViewComponents;

/// <summary>
/// Displays the total number of items in the customer's cart.
/// </summary>
public class CartCountViewComponent : ViewComponent
{
    private readonly ICartService _cartService;

    public CartCountViewComponent(ICartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = HttpContext.User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Content("0");

        var count = await _cartService.GetCartCountAsync(userId);

        return Content(count.ToString());
    }
}
