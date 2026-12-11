using System.ComponentModel.DataAnnotations;
using BookNest.Domain.Enums;

namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents the data required to create a rental request.
/// </summary>
public class CreateRentalDto
{
    /// <summary>
    /// Gets or sets the delivery method.
    /// </summary>
    [Required]
    public RentalDeliveryMethod DeliveryMethod { get; set; }

    /// <summary>
    /// Gets or sets the delivery address.
    /// Required when the delivery method is Delivery.
    /// </summary>
    [MaxLength(500)]
    public string? DeliveryAddress { get; set; }

    /// <summary>
    /// Gets or sets the requested book items.
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one book must be selected.")]
    public List<CreateRentalItemDto> Items { get; set; } = new();
}
