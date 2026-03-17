using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Handles the <see cref="GetAllProductsQuery"/> and returns a paged list of products.
/// </summary>
public sealed class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// Initializes a new instance of <see cref="GetAllProductsQueryHandler"/>.
    /// </summary>
    /// <param name="productRepository">The product repository.</param>
    public GetAllProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <summary>
    /// Handles pagination and optional filtering of the product catalogue.
    /// </summary>
    /// <param name="request">The paged query with optional search and category filters.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A <see cref="PagedResult{ProductDto}"/> with the matching products.</returns>
    public async Task<PagedResult<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var (products, totalCount) = await _productRepository.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            request.SearchTerm,
            cancellationToken);

        // Map domain entities to DTOs – keep presentation concerns out of the domain.
        var productDtos = products
            .Select(p => new ProductDto
            {
                Id            = p.Id,
                Name          = p.Name,
                Description   = p.Description,
                Price         = p.Price.Amount,
                Currency      = p.Price.Currency,
                StockQuantity = p.StockQuantity,
                Sku           = p.Sku,
                ImageUrl      = p.ImageUrl,
                IsActive      = p.IsActive,
                CategoryId    = p.CategoryId,
                CategoryName  = p.Category?.Name ?? string.Empty,
                IsInStock     = p.IsInStock()
            })
            .ToList();

        return new PagedResult<ProductDto>(productDtos, totalCount, request.PageNumber, request.PageSize);
    }
}
