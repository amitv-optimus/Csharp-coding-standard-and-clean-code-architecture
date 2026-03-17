using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Handles the <see cref="GetProductByIdQuery"/> by fetching a single product.
/// Returns <c>null</c> if no product with the given ID exists.
/// </summary>
public sealed class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// Initializes a new instance of <see cref="GetProductByIdQueryHandler"/>.
    /// </summary>
    /// <param name="productRepository">The product repository.</param>
    public GetProductByIdQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <inheritdoc />
    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            return null;

        return new ProductDto
        {
            Id            = product.Id,
            Name          = product.Name,
            Description   = product.Description,
            Price         = product.Price.Amount,
            Currency      = product.Price.Currency,
            StockQuantity = product.StockQuantity,
            Sku           = product.Sku,
            ImageUrl      = product.ImageUrl,
            IsActive      = product.IsActive,
            CategoryId    = product.CategoryId,
            CategoryName  = product.Category?.Name ?? string.Empty,
            IsInStock     = product.IsInStock()
        };
    }
}
