using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Query to retrieve a paged list of active products.
/// Implements <see cref="IRequest{TResponse}"/> so MediatR can route it to
/// <see cref="GetAllProductsQueryHandler"/>.
/// </summary>
/// <param name="PageNumber">The 1-based page number. Defaults to 1.</param>
/// <param name="PageSize">The number of products per page. Defaults to 10.</param>
/// <param name="SearchTerm">Optional search term to filter by name or description.</param>
/// <param name="CategoryId">Optional category ID to filter products by category.</param>
public sealed record GetAllProductsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    Guid? CategoryId = null) : IRequest<PagedResult<ProductDto>>;
