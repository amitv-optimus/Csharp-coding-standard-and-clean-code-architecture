using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderById;

/// <summary>
/// Query to retrieve a single order with all its items by ID.
/// </summary>
/// <param name="OrderId">The unique identifier of the order to fetch.</param>
public sealed record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderDto?>;
