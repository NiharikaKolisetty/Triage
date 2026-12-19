using System.Runtime.Serialization;

namespace Triage.Api.Models
{
    /// <summary>
    /// Represents the request model for user login.
    /// </summary>
    [DataContract]
    public class LoginRequest
    {
        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        [DataMember(Name = "email")]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the password of the user.
        /// </summary>
        [DataMember(Name = "password")]
        public string Password { get; set; } = null!;
    }
}
