using System.ComponentModel.DataAnnotations;

namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents a book and its requested quantity in a rental request.
/// </summary>
public class CreateRentalItemDto
{
    /// <summary>
    /// Gets or sets the ID of the book.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid book.")]
    public int BookId { get; set; }

    /// <summary>
    /// Gets or sets the requested quantity.
    /// </summary>
    [Range(1, 10, ErrorMessage = "Quantity must be between 1 and 10.")]
    public int Quantity { get; set; }
}
