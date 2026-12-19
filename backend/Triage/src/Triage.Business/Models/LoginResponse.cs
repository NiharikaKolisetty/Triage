using System.Runtime.Serialization;

namespace Triage.Business.Models
{
    /// <summary>
    /// Represents the response returned after a successful login.
    /// </summary>
    [DataContract]
    public class LoginResponse
    {
        /// <summary>
        /// Gets or sets the JWT access token.
        /// </summary>
        [DataMember(Name = "token")]
        public string Token { get; set; } = null!;

        /// <summary>
        /// Gets or sets the UTC time when the token expires.
        /// </summary>
        [DataMember(Name = "expiresAt")]
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user.
        /// </summary>
        [DataMember(Name = "userId")]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        [DataMember(Name = "email")]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the role of the user.
        /// </summary>
        [DataMember(Name = "role")]
        public string Role { get; set; } = null!;
    }
}
