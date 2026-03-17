namespace ECommerce.Domain.Interfaces.Repositories;

/// <summary>
/// Defines the Unit of Work pattern for grouping multiple repository operations
/// into a single atomic transaction.
/// </summary>
/// <remarks>
/// Use this to coordinate saves across multiple repositories within the same
/// database transaction. Only call <see cref="SaveChangesAsync"/> once per
/// request to commit all pending changes together.
/// </remarks>
public interface IUnitOfWork
{
    /// <summary>
    /// Persists all pending changes to the data store within a single transaction.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
