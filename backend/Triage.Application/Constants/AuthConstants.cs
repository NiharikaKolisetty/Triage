namespace Triage.Application.Constants;

public static class AuthConstants
{
    public const int PasswordResetTokenBytes = 32;
    public const int PasswordResetTokenExpiryMinutes = 15;

    public static class ValidationPatterns
    {
        public const string GmailRegex = @"^(?!\.)(?!.*\.\.)[a-zA-Z0-9._%+-]+(?<!\.)@gmail\.com$";
        public const string GmailErrorMessage =
            "Please enter a valid @gmail.com email address without leading, trailing, or consecutive dots.";

        public const string StrongPasswordRegex = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,100}$";
        public const string StrongPasswordErrorMessage =
            "Password must be at least 8 characters and include at least one uppercase letter, one lowercase letter, one digit, and one special character.";

        public const string ResetTokenHexRegex = @"^[0-9a-fA-F]{64}$";
        public const string ResetTokenHexErrorMessage =
            "Invalid reset token format.";

        public const string NameMinLengthErrorMessage =
            "Name must be at least 2 characters when provided.";
    }

    public static class ErrorMessages
    {
        public const string InvalidCredentials = "Invalid email or password.";
        public const string InvalidOrExpiredResetToken = "Invalid or expired password reset token.";
        public const string PasswordResetSucceeded = "Password has been reset successfully.";
        public const string ResetTokenGenerated = "Password reset token generated successfully.";
        public const string PasswordWhitespace = "Password cannot be empty or whitespace.";
        public const string NewPasswordWhitespace = "New password cannot be empty or whitespace.";
        public const string ResetTokenWhitespace = "Reset token cannot be empty or whitespace.";
        public const string SamePasswordNotAllowed = "New password must be different from your current password.";

        public static string DuplicateEmail(string email) =>
            $"A user with email '{email}' already exists.";

        public static string EmailNotFoundForReset(string email) =>
            $"Email '{email}' does not exist, so a password reset token will not be generated.";
    }
}