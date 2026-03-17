using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces.Repositories;

/// <summary>
/// Repository contract for <see cref="Product"/> aggregate root operations.
/// Extends the generic <see cref="IRepository{T}"/> with product-specific queries.
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    /// <summary>
    /// Retrieves all active products belonging to a specific category.
    /// </summary>
    /// <param name="categoryId">The category identifier to filter by.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A list of products in the specified category.</returns>
    Task<IReadOnlyList<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a product by its SKU code.
    /// </summary>
    /// <param name="sku">The Stock Keeping Unit code to search for.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The matching product, or <c>null</c> if not found.</returns>
    Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a paged list of active products.
    /// </summary>
    /// <param name="pageNumber">The 1-based page number.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="searchTerm">Optional search term to filter products by name or description.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A list of products for the requested page and the total count.</returns>
    Task<(IReadOnlyList<Product> Products, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
}
