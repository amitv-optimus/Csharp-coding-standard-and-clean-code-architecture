using ECommerce.Application.Common.Interfaces;
using ECommerce.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure;

/// <summary>
/// Extension methods for registering Infrastructure layer services with the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers all Infrastructure services: email, date-time, and other external integrations.
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Register the system clock – use a singleton since it carries no state.
        services.AddSingleton<IDateTimeService, DateTimeService>();

        // Register the email service – scoped is fine for stateless services.
        // TODO: Replace with a concrete SMTP/SendGrid client once email config is in place.
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }
}
