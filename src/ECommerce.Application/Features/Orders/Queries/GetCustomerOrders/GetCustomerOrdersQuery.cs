using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetCustomerOrders;

/// <summary>
/// Query to retrieve all orders placed by a specific customer.
/// </summary>
/// <param name="CustomerId">The customer's unique identifier.</param>
public sealed record GetCustomerOrdersQuery(Guid CustomerId) : IRequest<IReadOnlyList<OrderDto>>;
