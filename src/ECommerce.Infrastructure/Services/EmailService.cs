using ECommerce.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Services;

/// <summary>
/// A stub implementation of <see cref="IEmailService"/> that logs emails
/// instead of sending them. Replace this with a real provider (e.g., SendGrid, SMTP)
/// for production use.
/// </summary>
/// <remarks>
/// UNDONE: Wire this up to an actual email provider using the strategy pattern
/// or a dedicated EmailSettings configuration section.
/// </remarks>
public sealed class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="EmailService"/>.
    /// </summary>
    /// <param name="logger">Logger for recording email activity.</param>
    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public Task SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default)
    {
        // In production this would call SendGrid / SMTP / AWS SES.
        _logger.LogInformation(
            "Sending email to {Recipient} | Subject: {Subject}",
            request.To,
            request.Subject);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SendOrderConfirmationAsync(
        string customerEmail,
        string customerName,
        string orderNumber,
        CancellationToken cancellationToken = default)
    {
        var body = $"<h1>Order Confirmed</h1><p>Hi {customerName}, your order <strong>{orderNumber}</strong> has been placed.</p>";

        return SendEmailAsync(new EmailRequest
        {
            To      = customerEmail,
            Subject = $"Order Confirmation – {orderNumber}",
            Body    = body
        }, cancellationToken);
    }
}
