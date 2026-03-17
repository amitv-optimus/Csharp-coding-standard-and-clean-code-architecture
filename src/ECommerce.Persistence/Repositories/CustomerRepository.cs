using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ICustomerRepository"/>.
/// </summary>
public sealed class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    /// <summary>
    /// Initializes a new instance of <see cref="CustomerRepository"/>.
    /// </summary>
    /// <param name="dbContext">The scoped database context.</param>
    public CustomerRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    /// <inheritdoc />
    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Email == email.ToLowerInvariant(), cancellationToken);

    /// <inheritdoc />
    public async Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet
            .AnyAsync(c => c.Email == email.ToLowerInvariant(), cancellationToken);
}
