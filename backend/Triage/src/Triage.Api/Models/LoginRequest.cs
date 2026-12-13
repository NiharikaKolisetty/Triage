using System.ComponentModel.DataAnnotations;

namespace Triage.Api.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100)]
        public string Password { get; set; } = null!;
    }
}
