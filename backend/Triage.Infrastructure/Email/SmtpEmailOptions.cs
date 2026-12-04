namespace Triage.Infrastructure.Email;

public sealed class SmtpEmailOptions
{
    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 587;
    public string SenderName { get; init; } = "Triage Support";
    public string SenderEmail { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string AppPassword { get; init; } = string.Empty;
}