using FluentValidation.Results;

namespace Triage.Api.Common
{
    /// <summary>
    /// Helper extensions for FluentValidation results.
    /// </summary>
    public static class ValidationExtensions
    {
        /// <summary>
        /// Converts a failed <see cref="ValidationResult"/> into the standard <see cref="ApiResponse"/>.
        /// </summary>
        /// <param name="result">The validation result.</param>
        /// <returns>An <see cref="ApiResponse"/> containing every distinct error message.</returns>
        public static ApiResponse ToApiResponse(this ValidationResult result)
        {
            var errors = result.Errors
                .Select(e => e.ErrorMessage)
                .Distinct()
                .ToList();

            return ApiResponse.Fail(ConstantValues.ValidationFailed, errors);
        }
    }
}
