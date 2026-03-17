namespace ECommerce.Domain.Common;

/// <summary>
/// Abstract base class for all domain entities.
/// Provides a unique identifier, audit timestamps, and domain event support.
/// </summary>
/// <remarks>
/// All entities in the domain must inherit from this class.
/// This ensures consistent identity management and enables the domain event pattern.
/// </remarks>
public abstract class BaseEntity
{
    // Private backing field for domain events – not exposed directly to prevent
    // external modification of the event list.
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>Gets the unique identifier for this entity.</summary>
    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>Gets the UTC date and time when this entity was created.</summary>
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    /// <summary>Gets the UTC date and time when this entity was last modified. Null if never updated.</summary>
    public DateTime? UpdatedAt { get; protected set; }

    /// <summary>Gets the read-only collection of domain events raised by this entity.</summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Registers a domain event to be dispatched when the entity is persisted.
    /// </summary>
    /// <param name="domainEvent">The domain event to register.</param>
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clears all pending domain events.
    /// Should be called by the infrastructure layer after events have been dispatched.
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Sets the <see cref="UpdatedAt"/> timestamp to the current UTC time.
    /// Call this method whenever a derived entity modifies its state.
    /// </summary>
    protected void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;
}
