
using BookNest.Application.DTOs.Book;
using BookNest.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Web.Controllers;

public class HomeController : Controller
{
    private readonly IBookService _bookService;

    public HomeController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Displays the public book catalog.
    /// </summary>
    public async Task<IActionResult> Index(BookQueryDto query)
    {
        query.PageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
        query.PageSize = 20;

        var result = await _bookService.GetPagedAsync(query);

        ViewBag.Query = query;

        return View(result);
    }

    /// <summary>
    /// Displays public book details.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _bookService.GetByIdIncludingDeletedAsync(id);

        if (book == null || book.IsDeleted || !book.IsActive)
        {
            return NotFound();
        }

        return View(book);
    }
}
