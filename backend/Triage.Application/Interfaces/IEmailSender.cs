namespace Triage.Application.Interfaces;

public interface IEmailSender
{
    Task SendPasswordResetEmailAsync(
        string toEmail,
        string recipientName,
        string resetToken,
        int expiryMinutes,
        CancellationToken cancellationToken);
}