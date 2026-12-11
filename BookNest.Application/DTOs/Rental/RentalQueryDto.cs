using BookNest.Domain.Enums;

namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents the query parameters used to search and filter rentals.
/// </summary>
public class RentalQueryDto
{
    /// <summary>
    /// Gets or sets the customer search term.
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Gets or sets the rental status filter.
    /// </summary>
    public RentalStatus? Status { get; set; }

    /// <summary>
    /// Gets or sets the delivery method filter.
    /// </summary>
    public RentalDeliveryMethod? DeliveryMethod { get; set; }

    /// <summary>
    /// Gets or sets the page number.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = 10;
}
