using Triage.Core.Enums;

namespace Triage.Core.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public int? DepartmentId { get; set; }
        public string? PasswordResetTokenHash { get; set; }
        public DateTimeOffset? PasswordResetTokenExpiresAt { get; set; }
    }
}
