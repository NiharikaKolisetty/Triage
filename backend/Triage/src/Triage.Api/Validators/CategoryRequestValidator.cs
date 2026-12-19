using FluentValidation;
using Triage.Api.Common;
using Triage.Api.Models;

namespace Triage.Api.Validators
{
    /// <summary>
    /// Validates <see cref="CategoryRequest"/>.
    /// </summary>
    public class CategoryRequestValidator : AbstractValidator<CategoryRequest>
    {
        /// <summary>
        /// Initializes the validation rules.
        /// </summary>
        public CategoryRequestValidator()
        {
            RuleFor(x => x.CategoryCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Category code is required.")
                .MaximumLength(20).WithMessage("Category code cannot exceed 20 characters.")
                .Matches(ConstantValues.CodePattern).WithMessage(ConstantValues.CodePatternMessage);

            RuleFor(x => x.CategoryName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(100).WithMessage("Category name cannot exceed 100 characters.");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("Department is required.");
        }
    }
}
