using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Common.Behaviours;

/// <summary>
/// MediatR pipeline behaviour that logs the start and completion (or failure) of every request.
/// This provides a cross-cutting audit trail without any handlers being aware of it.
/// </summary>
/// <typeparam name="TRequest">The type of the incoming MediatR request.</typeparam>
/// <typeparam name="TResponse">The type of the response produced by the handler.</typeparam>
/// <remarks>
/// This behaviour is registered once in <c>DependencyInjection.cs</c> and automatically
/// applies to every command and query in the Application layer.
/// </remarks>
public sealed class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="LoggingBehaviour{TRequest, TResponse}"/>.
    /// </summary>
    /// <param name="logger">The logger provided by DI.</param>
    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("Handling {RequestName}: {@Request}", requestName, request);

        try
        {
            // MediatR 12+: RequestHandlerDelegate<T> is Func<Task<T>> – no CancellationToken parameter.
            var response = await next();
            _logger.LogInformation("Handled {RequestName} successfully.", requestName);
            return response;
        }
        catch (Exception ex)
        {
            // Log at Error level so that operations teams can triage failures quickly.
            _logger.LogError(ex, "Error handling {RequestName}: {Message}", requestName, ex.Message);
            throw;
        }
    }
}
