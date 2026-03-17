using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

/// <summary>
/// Represents a registered customer in the e-commerce system.
/// </summary>
/// <remarks>
/// Customer is an aggregate root. Use the factory method <see cref="Create"/> to instantiate.
/// </remarks>
public sealed class Customer : BaseEntity
{
    // EF Core requires a parameterless constructor for model materialisation.
    private Customer() { }

    /// <summary>Gets the customer's first name.</summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>Gets the customer's last name.</summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>Gets the customer's email address. Used as the unique login identifier.</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>Gets the customer's contact phone number.</summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>Gets the customer's default shipping address, if set.</summary>
    public Address? ShippingAddress { get; private set; }

    /// <summary>Gets the customer's order history (navigation property).</summary>
    public ICollection<Order> Orders { get; private set; } = [];

    /// <summary>Gets the full display name of the customer.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Creates a new <see cref="Customer"/> with the provided details.
    /// </summary>
    /// <param name="firstName">Customer's first name.</param>
    /// <param name="lastName">Customer's last name.</param>
    /// <param name="email">A valid email address.</param>
    /// <param name="phoneNumber">Optional contact number.</param>
    /// <returns>A new <see cref="Customer"/> instance.</returns>
    /// <exception cref="DomainException">Thrown when required fields are missing or invalid.</exception>
    public static Customer Create(string firstName, string lastName, string email, string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new DomainException("First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))  throw new DomainException("Last name cannot be empty.");
        if (string.IsNullOrWhiteSpace(email))     throw new DomainException("Email cannot be empty.");

        return new Customer
        {
            FirstName   = firstName.Trim(),
            LastName    = lastName.Trim(),
            Email       = email.Trim().ToLowerInvariant(),
            PhoneNumber = phoneNumber?.Trim()
        };
    }

    /// <summary>
    /// Updates the customer's personal information.
    /// </summary>
    /// <param name="firstName">New first name.</param>
    /// <param name="lastName">New last name.</param>
    /// <param name="phoneNumber">New phone number, or <c>null</c> to clear it.</param>
    public void UpdatePersonalInfo(string firstName, string lastName, string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new DomainException("First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))  throw new DomainException("Last name cannot be empty.");

        FirstName   = firstName.Trim();
        LastName    = lastName.Trim();
        PhoneNumber = phoneNumber?.Trim();
        MarkAsUpdated();
    }

    /// <summary>
    /// Sets or replaces the customer's default shipping address.
    /// </summary>
    /// <param name="address">The new shipping address.</param>
    public void SetShippingAddress(Address address)
    {
        ShippingAddress = address ?? throw new DomainException("Address cannot be null.");
        MarkAsUpdated();
    }
}
