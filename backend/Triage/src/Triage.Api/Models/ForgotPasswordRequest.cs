using System.ComponentModel.DataAnnotations;

namespace Triage.Api.Models
{
    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}