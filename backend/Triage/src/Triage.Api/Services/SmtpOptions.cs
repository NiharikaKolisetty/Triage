namespace Triage.Api.Services;

public class SmtpOptions
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;   // sender Gmail address
    public string Password { get; set; } = string.Empty;   // Google app password
}