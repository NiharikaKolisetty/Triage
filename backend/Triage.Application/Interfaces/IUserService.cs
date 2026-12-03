using Triage.Application.DTOs;

namespace Triage.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken);
    Task<LoginResult> LoginAsync(LoginUserDto dto, CancellationToken cancellationToken); 
    Task<UserResponseDto?> GetByIdAsync(int userId, CancellationToken cancellationToken);
    Task<ForgotPasswordResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken cancellationToken);
    Task<bool> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken);

}