namespace Triage.Business.Models
{
    /// <summary>
    /// Input for a login attempt.
    /// </summary>
    /// <param name="Email">The email address.</param>
    /// <param name="Password">The plain-text password.</param>
    public record LoginModel(string Email, string Password);
}
