using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Triage.Application.Interfaces;

namespace Triage.Infrastructure.Email;

public sealed class SmtpEmailSender(
    IOptions<SmtpEmailOptions> options,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly SmtpEmailOptions _options = options.Value;

    public async Task SendPasswordResetEmailAsync(
        string toEmail,
        string recipientName,
        string resetToken,
        int expiryMinutes,
        CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_options.SenderName, _options.SenderEmail));
        message.To.Add(new MailboxAddress(recipientName, toEmail));
        message.Subject = "Triage Password Reset Token";

        message.Body = new TextPart("plain")
        {
            Text =
                $"Hello {recipientName},\n\n" +
                $"Use this password reset token within {expiryMinutes} minutes:\n" +
                $"{resetToken}\n\n" +
                "If you did not request a password reset, you can ignore this email."
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.StartTls, cancellationToken);
        await client.AuthenticateAsync(_options.Username, _options.AppPassword, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);

        logger.LogInformation("Dispatched password reset email to {Email}", toEmail);
    }
}