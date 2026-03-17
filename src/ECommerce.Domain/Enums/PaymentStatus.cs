namespace ECommerce.Domain.Enums;

/// <summary>
/// Represents the payment processing status for a transaction.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Payment has not been initiated yet.</summary>
    NotStarted = 1,

    /// <summary>Payment is awaiting processing.</summary>
    Pending = 2,

    /// <summary>Payment was successfully completed.</summary>
    Completed = 3,

    /// <summary>Payment failed due to an error or rejection.</summary>
    Failed = 4,

    /// <summary>Payment has been refunded to the customer.</summary>
    Refunded = 5
}
