using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

/// <summary>
/// Represents a product available for purchase in the e-commerce store.
/// </summary>
/// <remarks>
/// <para>Product is an aggregate root. All changes to its state must go through
/// the methods defined on this class – never modify properties directly.</para>
/// <para>
/// Example usage:
/// <code>
/// var product = Product.Create("Laptop", "High-performance laptop", new Money(999.99m, "USD"), 50, categoryId);
/// product.UpdateStock(10);
/// </code>
/// </para>
/// </remarks>
public sealed class Product : BaseEntity
{
    // EF Core requires a parameterless constructor.
    private Product() { }

    /// <summary>Gets the product name.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Gets the detailed product description.</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Gets the unit price of the product.</summary>
    public Money Price { get; private set; } = null!;

    /// <summary>Gets the number of units currently available in stock.</summary>
    public int StockQuantity { get; private set; }

    /// <summary>Gets the URL or relative path to the product's main image.</summary>
    public string? ImageUrl { get; private set; }

    /// <summary>Gets the SKU (Stock Keeping Unit) for inventory tracking.</summary>
    public string Sku { get; private set; } = string.Empty;

    /// <summary>Gets whether the product is active and visible to customers.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Gets the foreign key to the <see cref="Category"/> this product belongs to.</summary>
    public Guid CategoryId { get; private set; }

    /// <summary>Gets the category this product belongs to (navigation property).</summary>
    public Category Category { get; private set; } = null!;

    /// <summary>
    /// Factory method to create a new <see cref="Product"/>.
    /// </summary>
    /// <param name="name">The product name.</param>
    /// <param name="description">The product description.</param>
    /// <param name="price">The unit price.</param>
    /// <param name="stockQuantity">Initial stock quantity. Must be non-negative.</param>
    /// <param name="categoryId">The identifier of the category this product belongs to.</param>
    /// <param name="sku">The unique Stock Keeping Unit code.</param>
    /// <param name="imageUrl">Optional URL of the product image.</param>
    /// <returns>A new, valid <see cref="Product"/> instance.</returns>
    /// <exception cref="DomainException">Thrown when any business rule is violated.</exception>
    public static Product Create(
        string name,
        string description,
        Money price,
        int stockQuantity,
        Guid categoryId,
        string sku,
        string? imageUrl = null)
    {
        ValidateInputs(name, description, price, stockQuantity, sku);

        return new Product
        {
            Name          = name.Trim(),
            Description   = description.Trim(),
            Price         = price,
            StockQuantity = stockQuantity,
            CategoryId    = categoryId,
            Sku           = sku.Trim().ToUpperInvariant(),
            ImageUrl      = imageUrl?.Trim()
        };
    }

    /// <summary>
    /// Updates the core product details.
    /// </summary>
    /// <param name="name">New product name.</param>
    /// <param name="description">New product description.</param>
    /// <param name="price">New unit price.</param>
    /// <param name="categoryId">New category identifier.</param>
    /// <param name="imageUrl">New image URL, or <c>null</c> to clear it.</param>
    public void Update(string name, string description, Money price, Guid categoryId, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))        throw new DomainException("Product name cannot be empty.");
        if (string.IsNullOrWhiteSpace(description)) throw new DomainException("Product description cannot be empty.");
        if (price is null)                          throw new DomainException("Product price is required.");

        Name        = name.Trim();
        Description = description.Trim();
        Price       = price;
        CategoryId  = categoryId;
        ImageUrl    = imageUrl?.Trim();
        MarkAsUpdated();
    }

    /// <summary>
    /// Increases the available stock by the given quantity.
    /// </summary>
    /// <param name="quantity">Number of units to add. Must be positive.</param>
    /// <exception cref="DomainException">Thrown when <paramref name="quantity"/> is not positive.</exception>
    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to add must be greater than zero.");

        StockQuantity += quantity;
        MarkAsUpdated();
    }

    /// <summary>
    /// Decreases the available stock when an order is placed.
    /// </summary>
    /// <param name="quantity">Number of units to deduct. Must be positive and not exceed current stock.</param>
    /// <exception cref="DomainException">Thrown when stock is insufficient.</exception>
    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to deduct must be greater than zero.");

        if (quantity > StockQuantity)
            throw new DomainException($"Insufficient stock. Requested: {quantity}, Available: {StockQuantity}.");

        StockQuantity -= quantity;
        MarkAsUpdated();
    }

    /// <summary>Deactivates the product so it no longer appears in the storefront.</summary>
    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    /// <summary>Reactivates a previously deactivated product.</summary>
    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    /// <summary>Returns <c>true</c> when there is at least one unit available for purchase.</summary>
    public bool IsInStock() => StockQuantity > 0;

    // Centralised validation to avoid duplication between Create and Update paths.
    private static void ValidateInputs(string name, string description, Money price, int stockQuantity, string sku)
    {
        if (string.IsNullOrWhiteSpace(name))        throw new DomainException("Product name cannot be empty.");
        if (string.IsNullOrWhiteSpace(description)) throw new DomainException("Product description cannot be empty.");
        if (price is null)                          throw new DomainException("Product price is required.");
        if (stockQuantity < 0)                      throw new DomainException("Stock quantity cannot be negative.");
        if (string.IsNullOrWhiteSpace(sku))         throw new DomainException("SKU cannot be empty.");
    }
}
