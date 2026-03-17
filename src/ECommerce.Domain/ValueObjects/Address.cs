using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Represents a physical postal address.
/// This is a value object – it has no identity of its own and is compared by its components.
/// </summary>
public sealed class Address : IEquatable<Address>
{
    /// <summary>Gets the street line (e.g., "123 Baker Street").</summary>
    public string Street { get; }

    /// <summary>Gets the city name.</summary>
    public string City { get; }

    /// <summary>Gets the state or province.</summary>
    public string State { get; }

    /// <summary>Gets the postal or ZIP code.</summary>
    public string PostalCode { get; }

    /// <summary>Gets the country name or ISO code.</summary>
    public string Country { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="Address"/> with all required components.
    /// </summary>
    /// <param name="street">The street line.</param>
    /// <param name="city">The city.</param>
    /// <param name="state">The state or province.</param>
    /// <param name="postalCode">The postal code.</param>
    /// <param name="country">The country.</param>
    /// <exception cref="DomainException">Thrown when any parameter is null or whitespace.</exception>
    public Address(string street, string city, string state, string postalCode, string country)
    {
        if (string.IsNullOrWhiteSpace(street))   throw new DomainException("Street cannot be empty.");
        if (string.IsNullOrWhiteSpace(city))     throw new DomainException("City cannot be empty.");
        if (string.IsNullOrWhiteSpace(state))    throw new DomainException("State cannot be empty.");
        if (string.IsNullOrWhiteSpace(postalCode)) throw new DomainException("Postal code cannot be empty.");
        if (string.IsNullOrWhiteSpace(country))  throw new DomainException("Country cannot be empty.");

        Street     = street.Trim();
        City       = city.Trim();
        State      = state.Trim();
        PostalCode = postalCode.Trim();
        Country    = country.Trim();
    }

    /// <inheritdoc />
    public bool Equals(Address? other)
    {
        if (other is null) return false;
        return Street == other.Street
            && City == other.City
            && State == other.State
            && PostalCode == other.PostalCode
            && Country == other.Country;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Address address && Equals(address);

    /// <inheritdoc />
    public override int GetHashCode() =>
        HashCode.Combine(Street, City, State, PostalCode, Country);

    /// <inheritdoc />
    public override string ToString() =>
        $"{Street}, {City}, {State} {PostalCode}, {Country}";

    /// <summary>Equality operator for <see cref="Address"/>.</summary>
    public static bool operator ==(Address? left, Address? right) => Equals(left, right);

    /// <summary>Inequality operator for <see cref="Address"/>.</summary>
    public static bool operator !=(Address? left, Address? right) => !Equals(left, right);
}
