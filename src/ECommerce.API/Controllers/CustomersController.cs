using ECommerce.Application.Features.Customers.Commands.CreateCustomer;
using ECommerce.Application.Features.Customers.DTOs;
using ECommerce.Application.Features.Customers.Queries.GetCustomerById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

/// <summary>
/// REST API endpoints for customer registration and profile management.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class CustomersController : ControllerBase
{
    private readonly ISender _sender;

    /// <summary>
    /// Initializes a new instance of <see cref="CustomersController"/>.
    /// </summary>
    /// <param name="sender">MediatR sender.</param>
    public CustomersController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Retrieves a customer profile by their unique identifier.
    /// </summary>
    /// <param name="id">The customer's GUID.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The matching <see cref="CustomerDto"/> or 404.</returns>
    /// <response code="200">Customer found and returned.</response>
    /// <response code="404">Customer not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCustomerByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Registers a new customer account.
    /// </summary>
    /// <param name="command">Customer registration details.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>201 Created with the new customer's ID.</returns>
    /// <response code="201">Customer registered successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="422">Email address already registered.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var customerId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = customerId }, new { id = customerId });
    }
}
