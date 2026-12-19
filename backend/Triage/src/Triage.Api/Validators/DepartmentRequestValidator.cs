using FluentValidation;
using Triage.Api.Common;
using Triage.Api.Models;

namespace Triage.Api.Validators
{
    /// <summary>
    /// Validates <see cref="DepartmentRequest"/>.
    /// </summary>
    public class DepartmentRequestValidator : AbstractValidator<DepartmentRequest>
    {
        /// <summary>
        /// Initializes the validation rules.
        /// </summary>
        public DepartmentRequestValidator()
        {
            RuleFor(x => x.DepartmentCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Department code is required.")
                .MaximumLength(20).WithMessage("Department code cannot exceed 20 characters.")
                .Matches(ConstantValues.CodePattern).WithMessage(ConstantValues.CodePatternMessage);

            RuleFor(x => x.DepartmentName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Department name is required.")
                .MaximumLength(100).WithMessage("Department name cannot exceed 100 characters.");
        }
    }
}
