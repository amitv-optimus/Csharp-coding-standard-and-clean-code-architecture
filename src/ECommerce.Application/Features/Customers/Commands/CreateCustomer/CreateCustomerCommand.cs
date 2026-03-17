using MediatR;

namespace ECommerce.Application.Features.Customers.Commands.CreateCustomer;

/// <summary>
/// Command to register a new customer account.
/// </summary>
/// <param name="FirstName">Customer's first name.</param>
/// <param name="LastName">Customer's last name.</param>
/// <param name="Email">Customer's unique email address.</param>
/// <param name="PhoneNumber">Optional contact phone number.</param>
public sealed record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber = null) : IRequest<Guid>;
