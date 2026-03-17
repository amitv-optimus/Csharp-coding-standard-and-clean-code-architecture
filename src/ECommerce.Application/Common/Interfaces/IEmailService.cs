namespace ECommerce.Application.Common.Interfaces;

/// <summary>Represents a request to send an email message.</summary>
public sealed class EmailRequest
{
    /// <summary>Gets or sets the recipient email address.</summary>
    public string To { get; set; } = string.Empty;

    /// <summary>Gets or sets the email subject line.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the HTML body of the email.</summary>
    public string Body { get; set; } = string.Empty;
}

/// <summary>
/// Contract for sending transactional email messages.
/// The concrete implementation lives in the Infrastructure layer.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email message asynchronously.
    /// </summary>
    /// <param name="request">The email details.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous send operation.</returns>
    Task SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an order confirmation email to the customer.
    /// </summary>
    /// <param name="customerEmail">The customer's email address.</param>
    /// <param name="customerName">The customer's display name.</param>
    /// <param name="orderNumber">The human-readable order number.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    Task SendOrderConfirmationAsync(
        string customerEmail,
        string customerName,
        string orderNumber,
        CancellationToken cancellationToken = default);
}
