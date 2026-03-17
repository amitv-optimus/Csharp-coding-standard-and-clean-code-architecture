namespace ECommerce.Application.Features.Orders.DTOs;

/// <summary>
/// Data Transfer Object representing a single line item within an order.
/// </summary>
public sealed class OrderItemDto
{
    /// <summary>Gets or sets the order item's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the referenced product identifier.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the product name at the time of purchase.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of units purchased.</summary>
    public int Quantity { get; set; }

    /// <summary>Gets or sets the unit price at the time of purchase.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the total price for this line (UnitPrice × Quantity).</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Gets or sets the ISO currency code.</summary>
    public string Currency { get; set; } = string.Empty;
}
