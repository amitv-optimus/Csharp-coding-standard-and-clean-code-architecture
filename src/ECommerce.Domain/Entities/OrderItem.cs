using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

/// <summary>
/// Represents a single line item within an <see cref="Order"/>.
/// Captures the product, quantity, and the unit price at the time of purchase.
/// </summary>
/// <remarks>
/// The unit price is denormalised here intentionally. This ensures the order history
/// remains accurate even if the product's price changes later.
/// </remarks>
public sealed class OrderItem : BaseEntity
{
    // EF Core requires a parameterless constructor.
    private OrderItem() { }

    /// <summary>Gets the foreign key to the parent <see cref="Order"/>.</summary>
    public Guid OrderId { get; private set; }

    /// <summary>Gets the foreign key to the <see cref="Product"/> being ordered.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the snapshot of the product name at the time of order placement.</summary>
    public string ProductName { get; private set; } = string.Empty;

    /// <summary>Gets the number of units ordered.</summary>
    public int Quantity { get; private set; }

    /// <summary>Gets the unit price at the time this item was added to the order.</summary>
    public Money UnitPrice { get; private set; } = null!;

    /// <summary>Gets the total price for this line item (UnitPrice × Quantity).</summary>
    public Money TotalPrice => UnitPrice.Multiply(Quantity);

    /// <summary>
    /// Creates a new <see cref="OrderItem"/>.
    /// </summary>
    /// <param name="orderId">Parent order identifier.</param>
    /// <param name="productId">Product identifier.</param>
    /// <param name="productName">The product name at time of purchase.</param>
    /// <param name="quantity">Number of units. Must be at least 1.</param>
    /// <param name="unitPrice">Price per unit at time of purchase.</param>
    /// <returns>A new <see cref="OrderItem"/> instance.</returns>
    /// <exception cref="DomainException">Thrown when any rule is violated.</exception>
    public static OrderItem Create(Guid orderId, Guid productId, string productName, int quantity, Money unitPrice)
    {
        if (quantity <= 0)                          throw new DomainException("Order item quantity must be at least 1.");
        if (string.IsNullOrWhiteSpace(productName)) throw new DomainException("Product name cannot be empty.");
        if (unitPrice is null)                      throw new DomainException("Unit price is required.");

        return new OrderItem
        {
            OrderId     = orderId,
            ProductId   = productId,
            ProductName = productName.Trim(),
            Quantity    = quantity,
            UnitPrice   = unitPrice
        };
    }
}
