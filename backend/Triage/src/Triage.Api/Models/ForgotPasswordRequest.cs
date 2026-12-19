using System.Runtime.Serialization;

namespace Triage.Api.Models
{
    /// <summary>
    /// Represents the request model for starting a password reset.
    /// </summary>
    [DataContract]
    public class ForgotPasswordRequest
    {
        /// <summary>
        /// Gets or sets the email address of the account.
        /// </summary>
        [DataMember(Name = "email")]
        public string Email { get; set; } = null!;
    }
}
