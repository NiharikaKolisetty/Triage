namespace Triage.Business.Models
{
    /// <summary>
    /// Possible outcomes of a login attempt.
    /// </summary>
    public enum LoginStatus
    {
        /// <summary>Credentials were valid.</summary>
        Success,

        /// <summary>No user exists for the email.</summary>
        UserNotFound,

        /// <summary>The stored password hash could not be read.</summary>
        InvalidStoredHash,

        /// <summary>The password did not match.</summary>
        WrongPassword
    }

    /// <summary>
    /// Result of a login attempt.
    /// </summary>
    /// <param name="Status">The outcome.</param>
    /// <param name="Response">The login payload when the outcome is <see cref="LoginStatus.Success"/>.</param>
    public record LoginResult(LoginStatus Status, LoginResponse? Response = null);
}
