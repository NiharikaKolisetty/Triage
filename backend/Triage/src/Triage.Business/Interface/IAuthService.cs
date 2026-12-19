using Triage.Business.Models;

namespace Triage.Business.Interface
{
    /// <summary>
    /// Business operations for registration, login and password recovery.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new customer account.
        /// </summary>
        /// <param name="model">The registration details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The created user, or <c>null</c> when the email is already registered.</returns>
        Task<RegisterResponse?> RegisterAsync(RegisterModel model, CancellationToken cancellationToken);

        /// <summary>
        /// Verifies credentials and issues a JWT.
        /// </summary>
        /// <param name="model">The login credentials.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The login outcome and, on success, the token details.</returns>
        Task<LoginResult> LoginAsync(LoginModel model, CancellationToken cancellationToken);

        /// <summary>
        /// Creates a password reset token and emails it. Does nothing when the account does not exist.
        /// </summary>
        /// <param name="email">The account email.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        Task ForgotPasswordAsync(string email, CancellationToken cancellationToken);

        /// <summary>
        /// Sets a new password when the reset token is valid.
        /// </summary>
        /// <param name="model">The email, token and new password.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><c>true</c> when the password was changed; otherwise <c>false</c>.</returns>
        Task<bool> ResetPasswordAsync(ResetPasswordModel model, CancellationToken cancellationToken);
    }
}
