using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Query to retrieve a single product by its unique identifier.
/// </summary>
/// <param name="Id">The product's unique identifier.</param>
public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
