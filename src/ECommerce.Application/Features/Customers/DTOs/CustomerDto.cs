namespace ECommerce.Application.Features.Customers.DTOs;

/// <summary>
/// Data Transfer Object for customer data.
/// </summary>
public sealed class CustomerDto
{
    /// <summary>Gets or sets the customer's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the customer's first name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's last name.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's full display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer's phone number.</summary>
    public string? PhoneNumber { get; set; }

    /// <summary>Gets or sets the customer's default shipping street address.</summary>
    public string? ShippingStreet { get; set; }

    /// <summary>Gets or sets the city part of the shipping address.</summary>
    public string? ShippingCity { get; set; }

    /// <summary>Gets or sets the state part of the shipping address.</summary>
    public string? ShippingState { get; set; }

    /// <summary>Gets or sets the postal code part of the shipping address.</summary>
    public string? ShippingPostalCode { get; set; }

    /// <summary>Gets or sets the country part of the shipping address.</summary>
    public string? ShippingCountry { get; set; }
}
