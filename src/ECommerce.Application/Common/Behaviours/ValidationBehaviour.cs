using FluentValidation;
using MediatR;

namespace ECommerce.Application.Common.Behaviours;

/// <summary>
/// MediatR pipeline behaviour that automatically validates incoming requests
/// using all registered <see cref="IValidator{T}"/> implementations before
/// the handler executes.
/// </summary>
/// <typeparam name="TRequest">The type of the MediatR request.</typeparam>
/// <typeparam name="TResponse">The type of the response.</typeparam>
/// <remarks>
/// If validation fails, a <see cref="ValidationException"/> is thrown,
/// which the global exception handler in the API layer converts to a 400 Bad Request.
/// </remarks>
public sealed class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    /// <summary>
    /// Initializes a new instance of <see cref="ValidationBehaviour{TRequest, TResponse}"/>.
    /// </summary>
    /// <param name="validators">All validators registered for <typeparamref name="TRequest"/>.</param>
    public ValidationBehaviour(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <inheritdoc />
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Skip validation if no validators are registered for this request type.
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        // Run all validators in parallel for performance.
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // Collect all failures across all validators.
        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count > 0)
            throw new ValidationException(failures);

        // MediatR 12+: call next() without CancellationToken.
        return await next();
    }
}
