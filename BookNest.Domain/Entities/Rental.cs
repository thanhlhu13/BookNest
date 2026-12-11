using BookNest.Domain.Enums;

namespace BookNest.Domain.Entities;

/// <summary>
/// Represents a customer's book rental transaction.
/// </summary>
public class Rental
{
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the ID of the customer who created the rental.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the rental delivery method.
    /// </summary>
    public RentalDeliveryMethod DeliveryMethod { get; set; }

    /// <summary>
    /// Gets or sets the rental status.
    /// </summary>
    public RentalStatus Status { get; set; } = RentalStatus.Pending;

    /// <summary>
    /// Gets or sets the delivery address.
    /// Required when the delivery method is Delivery.
    /// </summary>
    public string? DeliveryAddress { get; set; }

    /// <summary>
    /// Gets or sets the delivery fee.
    /// </summary>
    public decimal DeliveryFee { get; set; }

    /// <summary>
    /// Gets or sets the date when the rental was requested.
    /// </summary>
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the date when the rental was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Gets or sets the date when the books were handed over to the customer.
    /// </summary>
    public DateTime? RentalStartedAt { get; set; }

    /// <summary>
    /// Gets or sets the rental due date.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the date when all books were returned.
    /// </summary>
    public DateTime? ReturnedAt { get; set; }

    /// <summary>
    /// Gets or sets the date when the rental was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the rental items.
    /// </summary>
    public ICollection<RentalItem> RentalItems { get; set; } = new List<RentalItem>();

    /// <summary>
    /// Gets the requested book items in this rental.
    /// </summary>
    public ICollection<RentalRequestItem> RentalRequestItems { get; set; } =
        new List<RentalRequestItem>();
}
