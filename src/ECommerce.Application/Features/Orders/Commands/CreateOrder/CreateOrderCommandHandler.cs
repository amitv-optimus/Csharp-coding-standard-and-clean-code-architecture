using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

/// <summary>
/// Handles order creation by validating the customer and all requested products
/// exist, then building and persisting the order aggregate.
/// </summary>
public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of <see cref="CreateOrderCommandHandler"/>.
    /// </summary>
    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository    = orderRepository;
        _customerRepository = customerRepository;
        _productRepository  = productRepository;
        _unitOfWork         = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Verify the customer exists before creating the order.
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

        var shippingAddress = new Address(
            request.Street,
            request.City,
            request.State,
            request.PostalCode,
            request.Country);

        var order = Order.Create(customer.Id, shippingAddress);

        // Process each line item: verify stock and attach to the order.
        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            if (!product.IsActive)
                throw new DomainException($"Product '{product.Name}' is not available for purchase.");

            // Deduct the stock from the product – this enforces inventory integrity.
            product.DeductStock(item.Quantity);
            _productRepository.Update(product);

            order.AddItem(product.Id, product.Name, item.Quantity, product.Price);
        }

        await _orderRepository.AddAsync(order, cancellationToken);

        // A single SaveChanges call commits the order and all stock updates atomically.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}
