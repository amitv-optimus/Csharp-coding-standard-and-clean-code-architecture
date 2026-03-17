using ECommerce.Application.Features.Orders.Commands.CreateOrder;
using ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Application.Features.Orders.Queries.GetCustomerOrders;
using ECommerce.Application.Features.Orders.Queries.GetOrderById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

/// <summary>
/// REST API endpoints for placing and managing customer orders.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    /// <summary>
    /// Initializes a new instance of <see cref="OrdersController"/>.
    /// </summary>
    /// <param name="sender">MediatR sender.</param>
    public OrdersController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Retrieves a specific order with all its line items.
    /// </summary>
    /// <param name="id">The order's unique identifier.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The matching <see cref="OrderDto"/>, or 404 if not found.</returns>
    /// <response code="200">Order found and returned.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetOrderByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Retrieves all orders for a specific customer.
    /// </summary>
    /// <param name="customerId">The customer's unique identifier.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>A list of <see cref="OrderDto"/> for the customer.</returns>
    /// <response code="200">Orders returned (empty list if customer has none).</response>
    [HttpGet("customer/{customerId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCustomer(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCustomerOrdersQuery(customerId), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Places a new order for a customer.
    /// Deducts stock from each product and raises a domain event.
    /// </summary>
    /// <param name="command">The order creation payload including items and shipping address.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>201 Created with the new order's ID.</returns>
    /// <response code="201">Order placed successfully.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="404">Customer or product not found.</response>
    /// <response code="422">Insufficient stock or business rule violated.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var orderId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = orderId }, new { id = orderId });
    }

    /// <summary>
    /// Updates the status of an existing order (e.g., Confirmed → Paid → Shipped).
    /// </summary>
    /// <param name="id">The order's unique identifier.</param>
    /// <param name="command">The status update payload.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>204 No Content on success.</returns>
    /// <response code="204">Status updated successfully.</response>
    /// <response code="400">Invalid status transition.</response>
    /// <response code="404">Order not found.</response>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        if (id != command.OrderId)
            return BadRequest("Order ID in route does not match body.");

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }
}
