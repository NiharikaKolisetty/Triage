namespace Triage.Business.Models;

public record ResetPasswordModel(string Email, string Token, string NewPassword);