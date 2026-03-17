using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Persistence.Context;
using ECommerce.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Persistence;

/// <summary>
/// Extension methods for registering Persistence layer services with the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the EF Core database context, all repositories, and the unit of work.
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <param name="configuration">Application configuration, used to read the connection string.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register EF Core with SQL Server.
        // The connection string name "DefaultConnection" must match appsettings.json.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    // Enable automatic retry on transient SQL Server failures.
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                }));

        // Register the DbContext as the IApplicationDbContext abstraction for the Application layer.
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // Register the Unit of Work.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register all repositories.
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        return services;
    }
}
