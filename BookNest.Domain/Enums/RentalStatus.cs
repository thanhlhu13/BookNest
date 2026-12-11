namespace BookNest.Domain.Enums;

/// <summary>
/// Defines the lifecycle statuses of a rental.
/// </summary>
public enum RentalStatus
{
    /// <summary>
    /// Rental request is waiting for admin approval.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Rental request has been approved.
    /// </summary>
    Approved = 2,

    /// <summary>
    /// Books are ready for customer pickup.
    /// </summary>
    ReadyForPickup = 3,

    /// <summary>
    /// Books are being delivered to the customer.
    /// </summary>
    OutForDelivery = 4,

    /// <summary>
    /// Customer has received the books and the rental period has started.
    /// </summary>
    Active = 5,

    /// <summary>
    /// All books have been returned.
    /// </summary>
    Completed = 6,

    /// <summary>
    /// Rental request has been rejected by admin.
    /// </summary>
    Rejected = 7,

    /// <summary>
    /// Rental request has been cancelled.
    /// </summary>
    Cancelled = 8,
}
