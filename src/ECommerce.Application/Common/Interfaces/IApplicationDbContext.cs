using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the EF Core <c>DbContext</c> exposed to the Application layer.
/// The Application layer depends on this interface, not the concrete EF Core type,
/// preserving the Dependency Inversion Principle.
/// </summary>
/// <remarks>
/// The Persistence layer provides the concrete implementation of this interface.
/// Using an interface here also makes handlers testable without a real database.
/// </remarks>
public interface IApplicationDbContext
{
    /// <summary>Gets the products dataset.</summary>
    DbSet<Product> Products { get; }

    /// <summary>Gets the categories dataset.</summary>
    DbSet<Category> Categories { get; }

    /// <summary>Gets the orders dataset.</summary>
    DbSet<Order> Orders { get; }

    /// <summary>Gets the order items dataset.</summary>
    DbSet<OrderItem> OrderItems { get; }

    /// <summary>Gets the customers dataset.</summary>
    DbSet<Customer> Customers { get; }

    /// <summary>
    /// Saves all pending changes to the database within a single transaction.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The number of entity state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
