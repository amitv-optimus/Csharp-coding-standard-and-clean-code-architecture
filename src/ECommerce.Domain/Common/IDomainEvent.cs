using MediatR;

namespace ECommerce.Domain.Common;

/// <summary>
/// Marker interface for all domain events.
/// Implements <see cref="INotification"/> so MediatR can dispatch events
/// to all registered <see cref="INotificationHandler{TNotification}"/> implementations.
/// </summary>
/// <remarks>
/// Domain events represent things that happened in the domain.
/// They are raised by aggregate roots and dispatched after the transaction commits.
/// Example: <c>OrderCreatedEvent</c>, <c>OrderStatusChangedEvent</c>.
/// </remarks>
public interface IDomainEvent : INotification
{
    /// <summary>Gets the unique identifier of this event occurrence.</summary>
    Guid EventId { get; }

    /// <summary>Gets the UTC date and time when this event occurred.</summary>
    DateTime OccurredAt { get; }
}
