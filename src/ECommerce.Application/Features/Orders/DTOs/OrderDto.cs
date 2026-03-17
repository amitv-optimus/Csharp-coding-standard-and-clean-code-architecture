using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Orders.DTOs;

/// <summary>
/// Data Transfer Object representing an order for API responses.
/// </summary>
public sealed class OrderDto
{
    /// <summary>Gets or sets the order's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the human-readable order number (e.g., "ORD-20240315-XXXX").</summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the customer who placed the order.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the customer's full name.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the current order status.</summary>
    public OrderStatus Status { get; set; }

    /// <summary>Gets or sets the string representation of the order status.</summary>
    public string StatusName => Status.ToString();

    /// <summary>Gets or sets the total order value.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the ISO currency code for the total amount.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC timestamp when the order was placed.</summary>
    public DateTime OrderDate { get; set; }

    /// <summary>Gets or sets the line items in this order.</summary>
    public List<OrderItemDto> Items { get; set; } = [];
}
