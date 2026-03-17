using ECommerce.Application.Features.Customers.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Customers.Queries.GetCustomerById;

/// <summary>
/// Handles <see cref="GetCustomerByIdQuery"/> and maps the result to a <see cref="CustomerDto"/>.
/// </summary>
public sealed class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _customerRepository;

    /// <summary>
    /// Initializes a new instance of <see cref="GetCustomerByIdQueryHandler"/>.
    /// </summary>
    /// <param name="customerRepository">The customer repository.</param>
    public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    /// <inheritdoc />
    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);

        if (customer is null)
            return null;

        return new CustomerDto
        {
            Id                  = customer.Id,
            FirstName           = customer.FirstName,
            LastName            = customer.LastName,
            FullName            = customer.FullName,
            Email               = customer.Email,
            PhoneNumber         = customer.PhoneNumber,
            ShippingStreet      = customer.ShippingAddress?.Street,
            ShippingCity        = customer.ShippingAddress?.City,
            ShippingState       = customer.ShippingAddress?.State,
            ShippingPostalCode  = customer.ShippingAddress?.PostalCode,
            ShippingCountry     = customer.ShippingAddress?.Country
        };
    }
}
