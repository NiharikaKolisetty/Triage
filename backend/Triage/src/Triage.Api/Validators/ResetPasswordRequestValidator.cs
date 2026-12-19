using FluentValidation;
using Triage.Api.Common;
using Triage.Api.Models;

namespace Triage.Api.Validators
{
    /// <summary>
    /// Validates <see cref="ResetPasswordRequest"/>.
    /// </summary>
    public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
    {
        /// <summary>
        /// Initializes the validation rules.
        /// </summary>
        public ResetPasswordRequestValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not a valid email address.");

            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Reset token is required.");

            RuleFor(x => x.NewPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("New password is required.")
                .Length(8, 100).WithMessage(ConstantValues.PasswordLengthMessage)
                .Matches(ConstantValues.PasswordPattern).WithMessage(ConstantValues.PasswordPatternMessage);
        }
    }
}
