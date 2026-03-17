using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities;

/// <summary>
/// Represents a product category used to organise the product catalogue.
/// </summary>
public sealed class Category : BaseEntity
{
    // EF Core requires a parameterless constructor for materialisation.
    private Category() { }

    /// <summary>Gets the display name of this category.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Gets the optional text description of this category.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets whether this category is currently visible in the storefront.</summary>
    public bool IsActive { get; private set; } = true;

    // Navigation property – EF Core will populate this collection.
    /// <summary>Gets the products that belong to this category.</summary>
    public ICollection<Product> Products { get; private set; } = [];

    /// <summary>
    /// Creates a new <see cref="Category"/> with the given name and description.
    /// </summary>
    /// <param name="name">The display name. Must not be empty.</param>
    /// <param name="description">Optional descriptive text for the category.</param>
    /// <returns>A new <see cref="Category"/> instance.</returns>
    /// <exception cref="DomainException">Thrown when <paramref name="name"/> is null or whitespace.</exception>
    public static Category Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name cannot be empty.");

        return new Category
        {
            Name        = name.Trim(),
            Description = description?.Trim()
        };
    }

    /// <summary>
    /// Updates the name and description of this category.
    /// </summary>
    /// <param name="name">The new display name.</param>
    /// <param name="description">The new description, or <c>null</c> to clear it.</param>
    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name cannot be empty.");

        Name        = name.Trim();
        Description = description?.Trim();
        MarkAsUpdated();
    }

    /// <summary>Deactivates this category so it no longer appears in the storefront.</summary>
    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }
}
