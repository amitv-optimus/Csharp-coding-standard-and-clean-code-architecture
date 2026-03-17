using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ECommerce.Persistence.Context;

/// <summary>
/// The EF Core database context for the ECommerce application.
/// Implements <see cref="IApplicationDbContext"/> so that the Application layer
/// can interact with the database without a direct EF Core dependency.
/// </summary>
/// <remarks>
/// All entity type configurations are kept in separate <c>IEntityTypeConfiguration&lt;T&gt;</c>
/// classes under the <c>Configurations</c> folder and applied automatically via
/// <see cref="ModelBuilder.ApplyConfigurationsFromAssembly"/>.
/// </remarks>
public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    /// <summary>
    /// Initializes a new instance of <see cref="ApplicationDbContext"/>.
    /// </summary>
    /// <param name="options">EF Core options injected by the DI container.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    /// <inheritdoc />
    public DbSet<Product> Products => Set<Product>();

    /// <inheritdoc />
    public DbSet<Category> Categories => Set<Category>();

    /// <inheritdoc />
    public DbSet<Order> Orders => Set<Order>();

    /// <inheritdoc />
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <inheritdoc />
    public DbSet<Customer> Customers => Set<Customer>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all IEntityTypeConfiguration<T> classes in this assembly automatically.
        // This keeps OnModelCreating clean and each entity's config self-contained.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
