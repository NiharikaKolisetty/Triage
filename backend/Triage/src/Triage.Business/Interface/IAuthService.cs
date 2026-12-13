using Triage.Business.Models;

namespace Triage.Business.Interface;

public interface IAuthService
{
    Task<RegisterResponse?> RegisterAsync(RegisterModel model, CancellationToken cancellationToken);
    Task<LoginResult> LoginAsync(LoginModel model, CancellationToken cancellationToken);
    Task ForgotPasswordAsync(string email, CancellationToken cancellationToken);
    Task<bool> ResetPasswordAsync(ResetPasswordModel model, CancellationToken cancellationToken);
}