using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Customers.Commands.CreateCustomer;

/// <summary>
/// Handles the <see cref="CreateCustomerCommand"/> by registering a new customer.
/// </summary>
public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of <see cref="CreateCustomerCommandHandler"/>.
    /// </summary>
    /// <param name="customerRepository">Customer repository.</param>
    /// <param name="unitOfWork">Unit of work.</param>
    public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork         = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        // Enforce uniqueness of email at the application level before hitting DB constraints.
        var emailTaken = await _customerRepository.IsEmailRegisteredAsync(request.Email, cancellationToken);
        if (emailTaken)
            throw new DomainException($"The email address '{request.Email}' is already registered.");

        var customer = Customer.Create(request.FirstName, request.LastName, request.Email, request.PhoneNumber);

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}
