using Triage.Application.DTOs;

namespace Triage.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken);
    Task<UserResponseDto?> LoginAsync(LoginUserDto dto, CancellationToken cancellationToken);
    Task<UserResponseDto?> GetByIdAsync(int userId, CancellationToken cancellationToken);
}