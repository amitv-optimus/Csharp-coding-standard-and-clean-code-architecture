using ECommerce.Domain.Common;

namespace ECommerce.Domain.Events;

/// <summary>
/// Raised when a new order is successfully created.
/// Handlers can use this event to send an order confirmation email,
/// update analytics, or notify warehouse systems.
/// </summary>
public sealed class OrderCreatedEvent : IDomainEvent
{
    /// <summary>
    /// Initializes a new instance of <see cref="OrderCreatedEvent"/>.
    /// </summary>
    /// <param name="orderId">The identifier of the newly created order.</param>
    /// <param name="customerId">The identifier of the customer who placed the order.</param>
    public OrderCreatedEvent(Guid orderId, Guid customerId)
    {
        OrderId    = orderId;
        CustomerId = customerId;
    }

    /// <inheritdoc />
    public Guid EventId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredAt { get; } = DateTime.UtcNow;

    /// <summary>Gets the identifier of the order that was created.</summary>
    public Guid OrderId { get; }

    /// <summary>Gets the identifier of the customer who placed the order.</summary>
    public Guid CustomerId { get; }
}
