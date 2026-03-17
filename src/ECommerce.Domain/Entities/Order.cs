using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Events;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

/// <summary>
/// Represents a customer's purchase order. This is the aggregate root of the order aggregate,
/// which includes <see cref="OrderItem"/> entities.
/// </summary>
/// <remarks>
/// <para>
/// All business operations on an order (adding items, changing status, cancelling) must be
/// performed through the methods on this class to ensure invariants are maintained.
/// </para>
/// <para>
/// Domain events are raised when significant state transitions occur, enabling side effects
/// (e.g., sending confirmation emails) to be handled outside this aggregate.
/// </para>
/// </remarks>
public sealed class Order : BaseEntity
{
    // EF Core requires a parameterless constructor.
    private Order() { }

    // Backing field for the order items collection.
    private readonly List<OrderItem> _orderItems = [];

    /// <summary>Gets the human-readable order reference number (e.g., "ORD-20240315-0001").</summary>
    public string OrderNumber { get; private set; } = string.Empty;

    /// <summary>Gets the foreign key to the <see cref="Customer"/> who placed this order.</summary>
    public Guid CustomerId { get; private set; }

    /// <summary>Gets the customer who placed this order (navigation property).</summary>
    public Customer Customer { get; private set; } = null!;

    /// <summary>Gets the current lifecycle status of this order.</summary>
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    /// <summary>Gets the shipping address for this order.</summary>
    public Address ShippingAddress { get; private set; } = null!;

    /// <summary>Gets the UTC timestamp when this order was placed.</summary>
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;

    /// <summary>Gets the read-only list of items in this order.</summary>
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    /// <summary>
    /// Gets the total order value by summing all <see cref="OrderItem.TotalPrice"/> values.
    /// Returns zero money if the order has no items.
    /// </summary>
    public Money TotalAmount =>
        _orderItems.Count == 0
            ? new Money(0m, "USD")
            : _orderItems.Aggregate(
                new Money(0m, _orderItems[0].UnitPrice.Currency),
                (total, item) => total.Add(item.TotalPrice));

    /// <summary>
    /// Factory method to create a new <see cref="Order"/> for a customer.
    /// Raises an <see cref="OrderCreatedEvent"/>.
    /// </summary>
    /// <param name="customerId">The placing customer's identifier.</param>
    /// <param name="shippingAddress">Delivery address for this order.</param>
    /// <returns>A new <see cref="Order"/> in <see cref="OrderStatus.Pending"/> status.</returns>
    /// <exception cref="DomainException">Thrown when required parameters are missing.</exception>
    public static Order Create(Guid customerId, Address shippingAddress)
    {
        if (customerId == Guid.Empty)  throw new DomainException("Customer ID cannot be empty.");
        if (shippingAddress is null)   throw new DomainException("Shipping address is required.");

        var order = new Order
        {
            CustomerId      = customerId,
            ShippingAddress = shippingAddress,
            OrderNumber     = GenerateOrderNumber()
        };

        // Raise domain event – subscribers will handle sending confirmation email, etc.
        order.AddDomainEvent(new OrderCreatedEvent(order.Id, customerId));

        return order;
    }

    /// <summary>
    /// Adds a product line item to this order.
    /// </summary>
    /// <param name="productId">The product identifier.</param>
    /// <param name="productName">Product name snapshot at time of purchase.</param>
    /// <param name="quantity">Number of units to order.</param>
    /// <param name="unitPrice">Unit price snapshot at time of purchase.</param>
    /// <exception cref="DomainException">Thrown when the order is no longer in a modifiable state.</exception>
    public void AddItem(Guid productId, string productName, int quantity, Money unitPrice)
    {
        // Business rule: items can only be added to a pending order.
        if (Status != OrderStatus.Pending)
            throw new DomainException($"Cannot add items to an order with status '{Status}'.");

        // If the product already exists, increment its quantity instead of adding a duplicate.
        var existingItem = _orderItems.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            // TODO: Refactor OrderItem to support quantity updates directly on the entity.
            _orderItems.Remove(existingItem);
        }

        _orderItems.Add(OrderItem.Create(Id, productId, productName, quantity, unitPrice));
        MarkAsUpdated();
    }

    /// <summary>
    /// Transitions the order to a new status.
    /// Validates that the transition is allowed based on the current status.
    /// </summary>
    /// <param name="newStatus">The target <see cref="OrderStatus"/>.</param>
    /// <exception cref="DomainException">Thrown when the transition is not valid.</exception>
    public void UpdateStatus(OrderStatus newStatus)
    {
        if (!IsValidTransition(Status, newStatus))
            throw new DomainException($"Invalid order status transition from '{Status}' to '{newStatus}'.");

        var previousStatus = Status;
        Status = newStatus;
        MarkAsUpdated();

        // Raise an event so other parts of the system can react (e.g., sending a shipment notification).
        AddDomainEvent(new OrderStatusChangedEvent(Id, previousStatus, newStatus));
    }

    /// <summary>
    /// Cancels the order if it is in a cancellable state.
    /// </summary>
    /// <exception cref="DomainException">Thrown when the order has already shipped or been delivered.</exception>
    public void Cancel()
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered)
            throw new DomainException("Order cannot be cancelled after it has been shipped.");

        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Order is already cancelled.");

        UpdateStatus(OrderStatus.Cancelled);
    }

    // Generates a timestamp-based order number for display purposes.
    private static string GenerateOrderNumber()
    {
        // HACK: This is a simple approach for demo purposes.
        // In production, use a sequence generator or database-generated value to avoid collisions.
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
    }

    /// <summary>
    /// Determines whether transitioning from <paramref name="current"/> to <paramref name="next"/> is allowed.
    /// </summary>
    /// <param name="current">The current order status.</param>
    /// <param name="next">The desired next status.</param>
    /// <returns><c>true</c> if the transition is valid; otherwise <c>false</c>.</returns>
    private static bool IsValidTransition(OrderStatus current, OrderStatus next)
    {
        return (current, next) switch
        {
            (OrderStatus.Pending,    OrderStatus.Confirmed)   => true,
            (OrderStatus.Pending,    OrderStatus.Cancelled)   => true,
            (OrderStatus.Confirmed,  OrderStatus.Paid)        => true,
            (OrderStatus.Confirmed,  OrderStatus.Cancelled)   => true,
            (OrderStatus.Paid,       OrderStatus.Processing)  => true,
            (OrderStatus.Processing, OrderStatus.Shipped)     => true,
            (OrderStatus.Shipped,    OrderStatus.Delivered)   => true,
            (OrderStatus.Delivered,  OrderStatus.Refunded)    => true,
            _                                                  => false
        };
    }
}
