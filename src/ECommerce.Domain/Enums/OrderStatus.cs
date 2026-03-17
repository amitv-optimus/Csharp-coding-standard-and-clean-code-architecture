namespace ECommerce.Domain.Enums;

/// <summary>
/// Represents the lifecycle states of an order from placement to delivery or cancellation.
/// </summary>
public enum OrderStatus
{
    /// <summary>Order has been placed but not yet confirmed by the system.</summary>
    Pending = 1,

    /// <summary>Order has been confirmed and is awaiting payment.</summary>
    Confirmed = 2,

    /// <summary>Payment for the order has been received and verified.</summary>
    Paid = 3,

    /// <summary>Order items are being prepared and packed.</summary>
    Processing = 4,

    /// <summary>Order has been dispatched to the shipping carrier.</summary>
    Shipped = 5,

    /// <summary>Order has been delivered to the customer.</summary>
    Delivered = 6,

    /// <summary>Order has been cancelled before fulfilment.</summary>
    Cancelled = 7,

    /// <summary>A refund has been issued for this order.</summary>
    Refunded = 8
}
