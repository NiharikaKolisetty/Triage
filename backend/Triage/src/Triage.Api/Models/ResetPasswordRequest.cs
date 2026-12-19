using System.Runtime.Serialization;

namespace Triage.Api.Models
{
    /// <summary>
    /// Represents the request model for resetting a password with a token.
    /// </summary>
    [DataContract]
    public class ResetPasswordRequest
    {
        /// <summary>
        /// Gets or sets the email address of the account.
        /// </summary>
        [DataMember(Name = "email")]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the reset token that was sent to the user.
        /// </summary>
        [DataMember(Name = "token")]
        public string Token { get; set; } = null!;

        /// <summary>
        /// Gets or sets the new password.
        /// </summary>
        [DataMember(Name = "newPassword")]
        public string NewPassword { get; set; } = null!;
    }
}
