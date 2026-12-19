namespace Triage.Business.Models
{
    /// <summary>
    /// Input for registering a user.
    /// </summary>
    /// <param name="Name">The optional display name.</param>
    /// <param name="Email">The email address.</param>
    /// <param name="Password">The plain-text password.</param>
    public record RegisterModel(string? Name, string Email, string Password);
}
