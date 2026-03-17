using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces.Repositories;

/// <summary>
/// Repository contract for <see cref="Order"/> aggregate root operations.
/// </summary>
public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Retrieves an order along with its full <see cref="OrderItem"/> collection.
    /// </summary>
    /// <param name="orderId">The order's unique identifier.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The order with all items loaded, or <c>null</c> if not found.</returns>
    Task<Order?> GetOrderWithItemsAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all orders placed by a specific customer, newest first.
    /// </summary>
    /// <param name="customerId">The customer's unique identifier.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A list of orders for the customer.</returns>
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an order by its display order number (e.g., "ORD-20240315-XXXX").
    /// </summary>
    /// <param name="orderNumber">The human-readable order number.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The matching order, or <c>null</c> if not found.</returns>
    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
}
