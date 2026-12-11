namespace BookNest.Domain.Enums;

/// <summary>
/// Defines how customers receive rented books.
/// </summary>
public enum RentalDeliveryMethod
{
    /// <summary>
    /// Books are delivered to the customer's address.
    /// </summary>
    Delivery = 1,

    /// <summary>
    /// Customer picks up books at the store.
    /// </summary>
    StorePickup = 2,
}
