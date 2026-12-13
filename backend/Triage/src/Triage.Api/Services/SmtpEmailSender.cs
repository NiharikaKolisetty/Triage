using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Triage.Business.Interface;

namespace Triage.Api.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly SmtpOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Triage", _options.UserName));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Reset your Triage password";
            message.Body = new TextPart("plain")
            {
                Text = $"Your password reset token is:\n\n{token}\n\n" +
                       "It expires in 15 minutes. If you did not ask for this, ignore this email."
            };

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(_options.UserName, _options.Password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Not rethrown: a 500 only for real accounts would reveal which emails exist.
            _logger.LogError(ex, "Could not send the password reset email.");
        }
    }
}