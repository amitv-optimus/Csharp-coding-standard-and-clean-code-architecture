using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Handles the <see cref="CreateProductCommand"/> by creating and persisting a new product.
/// </summary>
public sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of <see cref="CreateProductCommandHandler"/>.
    /// </summary>
    /// <param name="productRepository">Repository for product persistence.</param>
    /// <param name="unitOfWork">Unit of work for committing the transaction.</param>
    public CreateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork        = unitOfWork;
    }

    /// <summary>
    /// Creates the product and returns its new identifier.
    /// </summary>
    /// <param name="request">The create product command.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The <see cref="Guid"/> of the newly created product.</returns>
    /// <exception cref="DomainException">Thrown if a product with the same SKU already exists.</exception>
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Business rule: SKU must be unique across the entire catalogue.
        var existingProduct = await _productRepository.GetBySkuAsync(request.Sku, cancellationToken);
        if (existingProduct is not null)
            throw new DomainException($"A product with SKU '{request.Sku}' already exists.");

        var price   = new Money(request.Price, request.Currency);
        var product = Product.Create(
            request.Name,
            request.Description,
            price,
            request.StockQuantity,
            request.CategoryId,
            request.Sku,
            request.ImageUrl);

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
