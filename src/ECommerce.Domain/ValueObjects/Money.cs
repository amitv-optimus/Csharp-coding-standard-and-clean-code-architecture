using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Represents a monetary amount with its associated currency.
/// This is a value object – two Money instances with the same amount and currency are equal.
/// </summary>
/// <remarks>
/// Value objects are immutable. All operations return a new <see cref="Money"/> instance.
/// This prevents accidental mutation of price data across the domain.
/// </remarks>
public sealed class Money : IEquatable<Money>
{
    /// <summary>Gets the decimal amount of money.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the ISO 4217 currency code (e.g., "USD", "EUR", "INR").</summary>
    public string Currency { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="Money"/>.
    /// </summary>
    /// <param name="amount">The monetary amount. Must be non-negative.</param>
    /// <param name="currency">The ISO 4217 currency code. Must not be null or empty.</param>
    /// <exception cref="DomainException">
    /// Thrown when <paramref name="amount"/> is negative or <paramref name="currency"/> is invalid.
    /// </exception>
    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new DomainException("Money amount cannot be negative.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("Currency code cannot be empty.");

        Amount = Math.Round(amount, 2);
        Currency = currency.ToUpperInvariant();
    }

    /// <summary>
    /// Adds two <see cref="Money"/> values together.
    /// </summary>
    /// <param name="other">The money to add.</param>
    /// <returns>A new <see cref="Money"/> with combined amount.</returns>
    /// <exception cref="DomainException">Thrown when the currencies do not match.</exception>
    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>
    /// Multiplies this monetary amount by a given quantity.
    /// Useful for calculating line-item totals.
    /// </summary>
    /// <param name="quantity">A positive integer multiplier.</param>
    /// <returns>A new <see cref="Money"/> representing the product.</returns>
    public Money Multiply(int quantity)
    {
        if (quantity < 0)
            throw new DomainException("Quantity cannot be negative.");

        return new Money(Amount * quantity, Currency);
    }

    // TODO: Add Subtract and Divide operations if discount or split-payment scenarios are needed.

    /// <inheritdoc />
    public bool Equals(Money? other)
    {
        if (other is null) return false;
        return Amount == other.Amount && Currency == other.Currency;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Money money && Equals(money);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    /// <inheritdoc />
    public override string ToString() => $"{Amount:F2} {Currency}";

    /// <summary>Equality operator for <see cref="Money"/>.</summary>
    public static bool operator ==(Money? left, Money? right) => Equals(left, right);

    /// <summary>Inequality operator for <see cref="Money"/>.</summary>
    public static bool operator !=(Money? left, Money? right) => !Equals(left, right);

    // Helper: Guards against cross-currency arithmetic which has no meaningful result.
    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"Cannot operate on different currencies: {Currency} and {other.Currency}.");
    }
}
