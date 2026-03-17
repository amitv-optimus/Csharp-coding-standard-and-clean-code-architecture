using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Events;

/// <summary>
/// Raised when an order transitions from one status to another.
/// Handlers can use this to trigger notifications (e.g., "Your order has shipped!")
/// or update reporting dashboards.
/// </summary>
public sealed class OrderStatusChangedEvent : IDomainEvent
{
    /// <summary>
    /// Initializes a new instance of <see cref="OrderStatusChangedEvent"/>.
    /// </summary>
    /// <param name="orderId">The identifier of the order that changed status.</param>
    /// <param name="previousStatus">The status before the change.</param>
    /// <param name="newStatus">The status after the change.</param>
    public OrderStatusChangedEvent(Guid orderId, OrderStatus previousStatus, OrderStatus newStatus)
    {
        OrderId        = orderId;
        PreviousStatus = previousStatus;
        NewStatus      = newStatus;
    }

    /// <inheritdoc />
    public Guid EventId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredAt { get; } = DateTime.UtcNow;

    /// <summary>Gets the identifier of the affected order.</summary>
    public Guid OrderId { get; }

    /// <summary>Gets the status before this transition.</summary>
    public OrderStatus PreviousStatus { get; }

    /// <summary>Gets the new status after this transition.</summary>
    public OrderStatus NewStatus { get; }
}
