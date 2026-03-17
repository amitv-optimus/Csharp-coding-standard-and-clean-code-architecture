using ECommerce.Application.Common.Behaviours;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ECommerce.Application;

/// <summary>
/// Extension methods for registering Application layer services with the DI container.
/// </summary>
/// <remarks>
/// Call <see cref="AddApplicationServices"/> in the API's <c>Program.cs</c>
/// to register all handlers, validators and pipeline behaviours.
/// </remarks>
public static class DependencyInjection
{
    /// <summary>
    /// Registers all Application layer services: MediatR handlers, FluentValidation validators,
    /// and MediatR pipeline behaviours (logging, validation).
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Register all IRequestHandler implementations found in this assembly.
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);

            // Register pipeline behaviours in order: logging runs first, then validation.
            config.AddOpenBehavior(typeof(LoggingBehaviour<,>));
            config.AddOpenBehavior(typeof(ValidationBehaviour<,>));
        });

        // Register all AbstractValidator<T> implementations found in this assembly.
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
