using System.Runtime.Serialization;

namespace Triage.Business.Models
{
    /// <summary>
    /// Represents the response returned after a successful registration.
    /// </summary>
    [DataContract]
    public class RegisterResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the new user.
        /// </summary>
        [DataMember(Name = "userId")]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the user.
        /// </summary>
        [DataMember(Name = "name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        [DataMember(Name = "email")]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the role assigned to the user.
        /// </summary>
        [DataMember(Name = "role")]
        public string Role { get; set; } = null!;
    }
}
