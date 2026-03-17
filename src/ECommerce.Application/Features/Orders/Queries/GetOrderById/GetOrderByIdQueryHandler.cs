using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderById;

/// <summary>
/// Handles <see cref="GetOrderByIdQuery"/> by fetching the order and mapping it to a DTO.
/// </summary>
public sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IOrderRepository _orderRepository;

    /// <summary>
    /// Initializes a new instance of <see cref="GetOrderByIdQueryHandler"/>.
    /// </summary>
    /// <param name="orderRepository">The order repository.</param>
    public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    /// <inheritdoc />
    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        // Load order with items in a single query to avoid N+1 problems.
        var order = await _orderRepository.GetOrderWithItemsAsync(request.OrderId, cancellationToken);

        if (order is null)
            return null;

        return new OrderDto
        {
            Id           = order.Id,
            OrderNumber  = order.OrderNumber,
            CustomerId   = order.CustomerId,
            CustomerName = order.Customer?.FullName ?? string.Empty,
            Status       = order.Status,
            TotalAmount  = order.TotalAmount.Amount,
            Currency     = order.TotalAmount.Currency,
            OrderDate    = order.OrderDate,
            Items        = order.OrderItems.Select(i => new OrderItemDto
            {
                Id          = i.Id,
                ProductId   = i.ProductId,
                ProductName = i.ProductName,
                Quantity    = i.Quantity,
                UnitPrice   = i.UnitPrice.Amount,
                TotalPrice  = i.TotalPrice.Amount,
                Currency    = i.UnitPrice.Currency
            }).ToList()
        };
    }
}
