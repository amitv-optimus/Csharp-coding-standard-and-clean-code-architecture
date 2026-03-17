namespace ECommerce.Application.Features.Products.DTOs;

/// <summary>
/// Data Transfer Object representing a product for API responses.
/// Decouples the domain model from the presentation layer.
/// </summary>
public sealed class ProductDto
{
    /// <summary>Gets or sets the product's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the product name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the product description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit price amount.</summary>
    public decimal Price { get; set; }

    /// <summary>Gets or sets the ISO currency code (e.g., "USD").</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the current stock quantity.</summary>
    public int StockQuantity { get; set; }

    /// <summary>Gets or sets the product SKU.</summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>Gets or sets the URL of the product image.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Gets or sets whether the product is active in the storefront.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the category identifier.</summary>
    public Guid CategoryId { get; set; }

    /// <summary>Gets or sets the category display name.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the product is currently in stock.</summary>
    public bool IsInStock { get; set; }
}
