using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

/// <summary>Represents a single product line item when creating an order.</summary>
/// <param name="ProductId">The product to order.</param>
/// <param name="Quantity">Number of units to order.</param>
public sealed record CreateOrderItemRequest(Guid ProductId, int Quantity);

/// <summary>
/// Command to place a new order for a customer.
/// </summary>
/// <param name="CustomerId">The identifier of the customer placing the order.</param>
/// <param name="Street">Delivery street address.</param>
/// <param name="City">Delivery city.</param>
/// <param name="State">Delivery state or province.</param>
/// <param name="PostalCode">Delivery postal code.</param>
/// <param name="Country">Delivery country.</param>
/// <param name="Items">The list of products and quantities being ordered.</param>
public sealed record CreateOrderCommand(
    Guid CustomerId,
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country,
    IReadOnlyList<CreateOrderItemRequest> Items) : IRequest<Guid>;
