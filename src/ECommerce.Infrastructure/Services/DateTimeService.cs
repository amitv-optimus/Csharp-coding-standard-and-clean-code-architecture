using ECommerce.Application.Common.Interfaces;

namespace ECommerce.Infrastructure.Services;

/// <summary>
/// Concrete implementation of <see cref="IDateTimeService"/> using the system clock.
/// Register this as a singleton since <see cref="DateTime.UtcNow"/> has no state.
/// </summary>
public sealed class DateTimeService : IDateTimeService
{
    /// <inheritdoc />
    public DateTime UtcNow => DateTime.UtcNow;
}
