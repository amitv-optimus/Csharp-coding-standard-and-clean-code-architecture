using MediatR;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Command to update an existing product's details.
/// </summary>
/// <param name="Id">The identifier of the product to update.</param>
/// <param name="Name">The new product name.</param>
/// <param name="Description">The new product description.</param>
/// <param name="Price">The new unit price amount.</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="CategoryId">The new category identifier.</param>
/// <param name="ImageUrl">The new image URL, or <c>null</c> to clear it.</param>
public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    Guid CategoryId,
    string? ImageUrl = null) : IRequest;
