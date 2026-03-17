using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

/// <summary>
/// Command to transition an order to a new status.
/// </summary>
/// <param name="OrderId">The order to update.</param>
/// <param name="NewStatus">The desired new status.</param>
public sealed record UpdateOrderStatusCommand(Guid OrderId, OrderStatus NewStatus) : IRequest;
