using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerce.Persistence.Repositories;

/// <summary>
/// Generic repository implementation using EF Core.
/// Provides standard CRUD operations for all aggregate roots.
/// </summary>
/// <typeparam name="T">The entity type managed by this repository.</typeparam>
public class BaseRepository<T> : IRepository<T> where T : class
{
    /// <summary>The EF Core DbContext. Exposed as protected so derived repositories can build custom queries.</summary>
    protected readonly ApplicationDbContext DbContext;

    /// <summary>The typed EF Core DbSet for entity type <typeparamref name="T"/>.</summary>
    protected readonly DbSet<T> DbSet;

    /// <summary>
    /// Initializes a new instance of <see cref="BaseRepository{T}"/>.
    /// </summary>
    /// <param name="dbContext">The scoped EF Core database context.</param>
    public BaseRepository(ApplicationDbContext dbContext)
    {
        DbContext = dbContext;
        DbSet     = dbContext.Set<T>();
    }

    /// <inheritdoc />
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking().ToListAsync(cancellationToken);

    /// <inheritdoc />
    public virtual async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking().Where(predicate).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public virtual void Update(T entity) => DbSet.Update(entity);

    /// <inheritdoc />
    public virtual void Delete(T entity) => DbSet.Remove(entity);

    /// <inheritdoc />
    public virtual async Task<bool> ExistsAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(predicate, cancellationToken);
}
