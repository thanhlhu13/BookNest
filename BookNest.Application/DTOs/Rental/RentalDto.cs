using BookNest.Domain.Enums;

namespace BookNest.Application.DTOs.Rental;

/// <summary>
/// Represents a rental transaction returned to the presentation layer.
/// </summary>
public class RentalDto
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public RentalDeliveryMethod DeliveryMethod { get; set; }

    public RentalStatus Status { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal DeliveryFee { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime? RentalStartedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? ReturnedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public decimal TotalRentalFee { get; set; }

    public decimal TotalDeposit { get; set; }

    /// <summary>
    /// Books requested by the customer.
    /// </summary>
    public ICollection<RentalRequestItemDto> RequestItems { get; set; } =
        new List<RentalRequestItemDto>();

    /// <summary>
    /// Physical book copies allocated to the rental.
    /// </summary>
    public ICollection<RentalItemDto> Items { get; set; } = new List<RentalItemDto>();
}
