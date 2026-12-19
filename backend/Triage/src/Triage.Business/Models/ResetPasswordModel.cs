namespace Triage.Business.Models
{
    /// <summary>
    /// Input for resetting a password.
    /// </summary>
    /// <param name="Email">The email address of the account.</param>
    /// <param name="Token">The reset token that was emailed to the user.</param>
    /// <param name="NewPassword">The new plain-text password.</param>
    public record ResetPasswordModel(string Email, string Token, string NewPassword);
}
