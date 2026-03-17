namespace ECommerce.Domain.Exceptions;

/// <summary>
/// Base exception class for all domain-specific errors.
/// Throw this (or a derived type) when a business rule is violated.
/// </summary>
/// <remarks>
/// Domain exceptions represent invalid domain state rather than infrastructure failures.
/// They should never wrap technical exceptions like <see cref="System.IO.IOException"/>.
/// </remarks>
public class DomainException : Exception
{
    /// <summary>
    /// Initializes a new instance of <see cref="DomainException"/> with a descriptive message.
    /// </summary>
    /// <param name="message">A human-readable description of the business rule that was violated.</param>
    public DomainException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of <see cref="DomainException"/> with a message and an inner exception.
    /// </summary>
    /// <param name="message">A human-readable description of the violation.</param>
    /// <param name="innerException">The underlying exception, if any.</param>
    public DomainException(string message, Exception innerException)
        : base(message, innerException) { }
}
