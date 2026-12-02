using Microsoft.AspNetCore.Identity;
using Triage.Application.DTOs;
using Triage.Application.Interfaces;
using Triage.Core.Entities;
using Triage.Core.Enums;

namespace Triage.Application.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new InvalidOperationException($"A user with email '{normalizedEmail}' already exists.");
        }

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = normalizedEmail,
            Role = UserRole.Customer,
            DepartmentId = null
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await userRepository.AddAsync(user, cancellationToken);

        return MapToResponseDto(user);
    }

    public async Task<UserResponseDto?> LoginAsync(LoginUserDto dto, CancellationToken cancellationToken)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return MapToResponseDto(user);
    }

    public async Task<UserResponseDto?> GetByIdAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : MapToResponseDto(user);
    }

    private static UserResponseDto MapToResponseDto(User user) =>
        new(user.UserId, user.Name, user.Email, user.Role, user.DepartmentId);
}