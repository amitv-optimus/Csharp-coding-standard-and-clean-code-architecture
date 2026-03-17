namespace ECommerce.Domain.Exceptions;

/// <summary>
/// Exception thrown when a requested resource cannot be found.
/// Maps to HTTP 404 Not Found in the Presentation layer.
/// </summary>
public sealed class NotFoundException : DomainException
{
    /// <summary>
    /// Initializes a new instance of <see cref="NotFoundException"/>.
    /// </summary>
    /// <param name="entityName">The name of the entity type that was not found (e.g., "Product").</param>
    /// <param name="id">The identifier that was searched for.</param>
    public NotFoundException(string entityName, object id)
        : base($"{entityName} with id '{id}' was not found.") { }
}
