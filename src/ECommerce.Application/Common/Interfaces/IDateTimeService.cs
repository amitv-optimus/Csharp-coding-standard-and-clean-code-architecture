namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Provides a consistent way to obtain the current date and time.
/// Using an interface instead of <c>DateTime.UtcNow</c> directly makes
/// code deterministic and testable.
/// </summary>
public interface IDateTimeService
{
    /// <summary>Gets the current UTC date and time.</summary>
    DateTime UtcNow { get; }
}
