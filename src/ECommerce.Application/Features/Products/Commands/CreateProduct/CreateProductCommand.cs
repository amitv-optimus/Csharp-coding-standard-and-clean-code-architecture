using MediatR;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Command to create a new product in the catalogue.
/// Commands are write operations (CQS principle) – they change state and do not return data
/// beyond a confirmation identifier.
/// </summary>
/// <param name="Name">The product name.</param>
/// <param name="Description">Detailed product description.</param>
/// <param name="Price">Unit price amount.</param>
/// <param name="Currency">ISO 4217 currency code (e.g., "USD").</param>
/// <param name="StockQuantity">Initial stock quantity.</param>
/// <param name="CategoryId">The category this product belongs to.</param>
/// <param name="Sku">Unique Stock Keeping Unit code.</param>
/// <param name="ImageUrl">Optional URL for the product image.</param>
public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    Guid CategoryId,
    string Sku,
    string? ImageUrl = null) : IRequest<Guid>;
