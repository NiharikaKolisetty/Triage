using System.ComponentModel.DataAnnotations;

namespace Triage.Api.Models
{
    public class RegisterRequest
    {
        [StringLength(100)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(256)]
        [RegularExpression(@"^(?i)[a-z0-9._%+-]+@gmail\.com$",
            ErrorMessage = "Email must be a valid @gmail.com address.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$",
            ErrorMessage = "Password needs an uppercase letter, a lowercase letter, a number and a special character.")]
        public string Password { get; set; } = null!;
    }
}