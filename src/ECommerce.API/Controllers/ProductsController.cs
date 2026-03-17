using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Application.Features.Products.Commands.DeleteProduct;
using ECommerce.Application.Features.Products.Commands.UpdateProduct;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Application.Features.Products.Queries.GetAllProducts;
using ECommerce.Application.Features.Products.Queries.GetProductById;
using ECommerce.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

/// <summary>
/// REST API endpoints for managing the product catalogue.
/// </summary>
/// <remarks>
/// All routes follow the convention: <c>api/products</c>.
/// Responses use standard HTTP status codes and RFC 7807 Problem Details on errors.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ProductsController : ControllerBase
{
    private readonly ISender _sender;

    /// <summary>
    /// Initializes a new instance of <see cref="ProductsController"/>.
    /// </summary>
    /// <param name="sender">MediatR sender for dispatching commands and queries.</param>
    public ProductsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Retrieves a paged list of active products with optional search and category filtering.
    /// </summary>
    /// <param name="pageNumber">1-based page number (default: 1).</param>
    /// <param name="pageSize">Items per page (default: 10).</param>
    /// <param name="searchTerm">Optional keyword to filter products by name or description.</param>
    /// <param name="categoryId">Optional category GUID to filter products.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>A paged list of <see cref="ProductDto"/>.</returns>
    /// <response code="200">Returns the paged product list.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query  = new GetAllProductsQuery(pageNumber, pageSize, searchTerm, categoryId);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a single product by its unique identifier.
    /// </summary>
    /// <param name="id">The product's GUID.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The matching <see cref="ProductDto"/> or 404 if not found.</returns>
    /// <response code="200">Product found and returned.</response>
    /// <response code="404">No product found with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Creates a new product in the catalogue.
    /// </summary>
    /// <param name="command">The product creation payload.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>A 201 Created response with the new product's URI.</returns>
    /// <response code="201">Product created successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="422">A business rule was violated (e.g., duplicate SKU).</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var productId = await _sender.Send(command, cancellationToken);

        // Returns a Location header pointing to the newly created resource.
        return CreatedAtAction(nameof(GetById), new { id = productId }, new { id = productId });
    }

    /// <summary>
    /// Updates an existing product's details.
    /// </summary>
    /// <param name="id">The identifier of the product to update.</param>
    /// <param name="command">The update payload.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>204 No Content on success.</returns>
    /// <response code="204">Product updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="404">Product not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        // Ensure the route ID and the body ID match to prevent unintended updates.
        if (id != command.Id)
            return BadRequest("ID in route does not match ID in request body.");

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deactivates (soft-deletes) a product so it no longer appears in the storefront.
    /// </summary>
    /// <param name="id">The GUID of the product to deactivate.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>204 No Content on success.</returns>
    /// <response code="204">Product deactivated successfully.</response>
    /// <response code="404">Product not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteProductCommand(id), cancellationToken);
        return NoContent();
    }
}
