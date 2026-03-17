using ECommerce.Application.Features.Customers.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Customers.Queries.GetCustomerById;

/// <summary>
/// Query to retrieve a customer by their unique identifier.
/// </summary>
/// <param name="Id">The customer's unique identifier.</param>
public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;
