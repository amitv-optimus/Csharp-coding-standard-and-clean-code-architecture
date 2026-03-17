using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetCustomerOrders;

/// <summary>
/// Handles <see cref="GetCustomerOrdersQuery"/> by fetching all orders for a customer.
/// </summary>
public sealed class GetCustomerOrdersQueryHandler : IRequestHandler<GetCustomerOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    /// <summary>
    /// Initializes a new instance of <see cref="GetCustomerOrdersQueryHandler"/>.
    /// </summary>
    /// <param name="orderRepository">The order repository.</param>
    public GetCustomerOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderDto>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        return orders.Select(order => new OrderDto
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
        }).ToList().AsReadOnly();
    }
}
