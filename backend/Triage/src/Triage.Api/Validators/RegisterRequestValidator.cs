using FluentValidation;
using Triage.Api.Common;
using Triage.Api.Models;

namespace Triage.Api.Validators
{
    /// <summary>
    /// Validates <see cref="RegisterRequest"/>.
    /// </summary>
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        /// <summary>
        /// Initializes the validation rules.
        /// </summary>
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(256).WithMessage("Email cannot exceed 256 characters.")
                .Matches(ConstantValues.GmailPattern).WithMessage(ConstantValues.GmailPatternMessage);

            RuleFor(x => x.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Password is required.")
                .Length(8, 100).WithMessage(ConstantValues.PasswordLengthMessage)
                .Matches(ConstantValues.PasswordPattern).WithMessage(ConstantValues.PasswordPatternMessage);
        }
    }
}
