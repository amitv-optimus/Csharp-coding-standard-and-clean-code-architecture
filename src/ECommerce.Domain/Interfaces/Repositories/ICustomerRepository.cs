using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces.Repositories;

/// <summary>
/// Repository contract for <see cref="Customer"/> aggregate root operations.
/// </summary>
public interface ICustomerRepository : IRepository<Customer>
{
    /// <summary>
    /// Retrieves a customer by their registered email address.
    /// </summary>
    /// <param name="email">The email address to look up (case-insensitive).</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The matching customer, or <c>null</c> if not found.</returns>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether an email address is already registered.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns><c>true</c> if the email is taken; otherwise <c>false</c>.</returns>
    Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken = default);
}
