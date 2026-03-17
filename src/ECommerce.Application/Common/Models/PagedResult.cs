namespace ECommerce.Application.Common.Models;

/// <summary>
/// Wraps a list of items along with pagination metadata.
/// Returned by queries that support paging.
/// </summary>
/// <typeparam name="T">The type of item in the page.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>Gets the items on the current page.</summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Gets the current 1-based page number.</summary>
    public int PageNumber { get; }

    /// <summary>Gets the maximum number of items per page.</summary>
    public int PageSize { get; }

    /// <summary>Gets the total number of items across all pages.</summary>
    public int TotalCount { get; }

    /// <summary>Gets the total number of pages.</summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>Gets whether there is a page before this one.</summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>Gets whether there is a page after this one.</summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Initializes a new instance of <see cref="PagedResult{T}"/>.
    /// </summary>
    /// <param name="items">The items for the current page.</param>
    /// <param name="totalCount">The total number of items across all pages.</param>
    /// <param name="pageNumber">The current 1-based page number.</param>
    /// <param name="pageSize">The number of items per page.</param>
    public PagedResult(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items       = items;
        TotalCount  = totalCount;
        PageNumber  = pageNumber;
        PageSize    = pageSize;
    }
}
