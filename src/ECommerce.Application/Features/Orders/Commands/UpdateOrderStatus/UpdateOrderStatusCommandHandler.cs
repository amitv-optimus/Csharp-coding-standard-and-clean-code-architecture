using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

/// <summary>
/// Handles the <see cref="UpdateOrderStatusCommand"/> by loading the order and
/// delegating the status transition to the domain entity.
/// </summary>
public sealed class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of <see cref="UpdateOrderStatusCommandHandler"/>.
    /// </summary>
    /// <param name="orderRepository">The order repository.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    public UpdateOrderStatusCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork      = unitOfWork;
    }

    /// <inheritdoc />
    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);

        // The domain entity enforces the valid state machine transitions.
        order.UpdateStatus(request.NewStatus);

        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
