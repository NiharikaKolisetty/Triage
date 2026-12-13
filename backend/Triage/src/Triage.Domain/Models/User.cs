using System.ComponentModel.DataAnnotations;

namespace Triage.Domain.Models
{
    /// <summary>
    /// Represents an application user account.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the unique primary key identifier for the user.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the optional display name of the user.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the user's email address used for sign-in and communication.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the user's password or hashed password credential.
        /// </summary>
        [Required]
        public string Password { get; set; } = null!;

        /// <summary>
        /// Gets or sets the authorization role assigned to the user.
        /// </summary>
        [Required]
        public string Role { get; set; } = null!;

        /// <summary>
        /// Gets or sets the optional department identifier for users with an agent role.
        /// </summary>
        public int? DepartmentId { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the user record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>SHA-256 hash of the current password reset token.</summary>
        public string? PasswordResetTokenHash { get; set; }

        /// <summary>UTC time when the reset token stops working.</summary>
        public DateTime? PasswordResetTokenExpiresAt { get; set; }
    }
}