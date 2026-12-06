using System.ComponentModel.DataAnnotations;
using Triage.Application.Constants;
using Triage.Core.Enums;

namespace Triage.Application.DTOs;

public record RegisterUserDto(
    [MaxLength(120)]
    [NonEmptyMinLength(2, ErrorMessage = AuthConstants.ValidationPatterns.NameMinLengthErrorMessage)]
    string? Name,
    [Required, EmailAddress, StringLength(256)]
    [RegularExpression(AuthConstants.ValidationPatterns.GmailRegex,
        ErrorMessage = AuthConstants.ValidationPatterns.GmailErrorMessage)]
    string Email,
    [Required, StringLength(100, MinimumLength = 8)]
    [RegularExpression(AuthConstants.ValidationPatterns.StrongPasswordRegex,
        ErrorMessage = AuthConstants.ValidationPatterns.StrongPasswordErrorMessage)]
    string Password
);

public record LoginUserDto(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 1)] string Password
);

public record ForgotPasswordDto(
    [Required, EmailAddress, StringLength(256)]
    [RegularExpression(AuthConstants.ValidationPatterns.GmailRegex,
        ErrorMessage = AuthConstants.ValidationPatterns.GmailErrorMessage)]
    string Email
);

public record ResetPasswordDto(
    [Required, EmailAddress, StringLength(256)]
    [RegularExpression(AuthConstants.ValidationPatterns.GmailRegex,
        ErrorMessage = AuthConstants.ValidationPatterns.GmailErrorMessage)]
    string Email,
    [Required, StringLength(64, MinimumLength = 64)]
    [RegularExpression(AuthConstants.ValidationPatterns.ResetTokenHexRegex,
        ErrorMessage = AuthConstants.ValidationPatterns.ResetTokenHexErrorMessage)]
    string Token,
    [Required, StringLength(100, MinimumLength = 8)]
    [RegularExpression(AuthConstants.ValidationPatterns.StrongPasswordRegex,
        ErrorMessage = AuthConstants.ValidationPatterns.StrongPasswordErrorMessage)]
    string NewPassword
);

public record UserResponseDto(
    int UserId,
    string Name,
    string Email,
    UserRole Role,
    int? DepartmentId
);

public record LoginResult(
    bool IsSuccess,
    UserResponseDto? User,
    string? FailureReason
);

public record ForgotPasswordResponseDto(
    string Message,
    string? ResetToken
);

public record AuthResponseDto(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    UserResponseDto User
);

public sealed class NonEmptyMinLengthAttribute(int minLength) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text))
        {
            return ValidationResult.Success;
        }

        return text.Trim().Length >= minLength
            ? ValidationResult.Success
            : new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
    }
}