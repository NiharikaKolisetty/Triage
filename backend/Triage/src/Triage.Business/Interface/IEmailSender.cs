namespace Triage.Business.Interface
{
    /// <summary>
    /// Sends emails on behalf of the business layer.
    /// </summary>
    public interface IEmailSender
    {
        /// <summary>
        /// Sends the password reset token to the user.
        /// </summary>
        /// <param name="email">The recipient address.</param>
        /// <param name="token">The plain-text reset token.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken);
    }
}
