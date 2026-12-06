using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Triage.Application.Constants;
using Triage.Application.DTOs;
using Triage.Application.Interfaces;
using Triage.Core.Entities;
using Triage.Core.Enums;

namespace Triage.Application.Services;

public class UserService(
    IUserRepository userRepository,
    IEmailSender emailSender,
    ILogger<UserService> logger) : IUserService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    // Computed once. Used to spend the same CPU time when an account doesn't exist,
    // so response time doesn't reveal which emails are registered.
    private static readonly string DummyPasswordHash =
        new PasswordHasher<User>().HashPassword(new User(), "timing-equalizer-Password1!");

    public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            logger.LogWarning("Registration rejected: password was whitespace-only");
            throw new ArgumentException(AuthConstants.ErrorMessages.PasswordWhitespace, nameof(dto));
        }

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            logger.LogWarning("Registration rejected: email already registered");
            throw new InvalidOperationException(AuthConstants.ErrorMessages.DuplicateEmail(normalizedEmail));
        }

        var resolvedName = string.IsNullOrWhiteSpace(dto.Name)
            ? normalizedEmail.Split('@')[0]
            : dto.Name.Trim();

        var user = new User
        {
            Name = resolvedName,
            Email = normalizedEmail,
            Role = UserRole.Customer,
            DepartmentId = null
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await userRepository.AddAsync(user, cancellationToken);
        logger.LogInformation("Registered new customer user {UserId}", user.UserId);

        return MapToResponseDto(user);
    }

    public async Task<LoginResult> LoginAsync(LoginUserDto dto, CancellationToken cancellationToken)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null)
        {
            // Burn the same time as a real password check (prevents timing-based enumeration).
            _passwordHasher.VerifyHashedPassword(new User(), DummyPasswordHash, dto.Password);
            logger.LogWarning("Login failed: no matching account");
            return new LoginResult(false, null, "AccountNotFound");
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Login failed: incorrect password for user {UserId}", user.UserId);
            return new LoginResult(false, null, "InvalidPassword");
        }

        logger.LogInformation("Login succeeded for user {UserId}", user.UserId);
        return new LoginResult(true, MapToResponseDto(user), null);
    }

    public async Task<ForgotPasswordResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken cancellationToken)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null)
        {
            logger.LogWarning("Password reset requested for an unknown account");
            // Same response as the success case, so callers can't tell if the email exists.
            return new ForgotPasswordResponseDto(AuthConstants.ErrorMessages.ResetRequestAccepted, null);
        }

        var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(AuthConstants.PasswordResetTokenBytes));
        user.PasswordResetTokenHash = ComputeSha256(rawToken);
        user.PasswordResetTokenExpiresAt = DateTimeOffset.UtcNow.AddMinutes(AuthConstants.PasswordResetTokenExpiryMinutes);

        await userRepository.UpdateAsync(user, cancellationToken);

        // Dispatch the raw token via email rather than returning it in the HTTP response body.
        await emailSender.SendPasswordResetEmailAsync(
            user.Email,
            user.Name,
            rawToken,
            AuthConstants.PasswordResetTokenExpiryMinutes,
            cancellationToken);

        logger.LogInformation("Generated and emailed password reset token for user {UserId}", user.UserId);

        return new ForgotPasswordResponseDto(AuthConstants.ErrorMessages.ResetRequestAccepted, null);
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Token))
        {
            logger.LogWarning("Password reset rejected: empty or whitespace token");
            throw new ArgumentException(AuthConstants.ErrorMessages.ResetTokenWhitespace, nameof(dto));
        }

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            logger.LogWarning("Password reset rejected: whitespace-only password");
            throw new ArgumentException(AuthConstants.ErrorMessages.NewPasswordWhitespace, nameof(dto));
        }

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null ||
            string.IsNullOrWhiteSpace(user.PasswordResetTokenHash) ||
            user.PasswordResetTokenExpiresAt is null)
        {
            logger.LogWarning("Password reset failed: invalid state or missing token");
            return false;
        }

        if (user.PasswordResetTokenExpiresAt <= DateTimeOffset.UtcNow)
        {
            logger.LogWarning("Password reset failed: token expired for user {UserId}", user.UserId);
            user.PasswordResetTokenHash = null;
            user.PasswordResetTokenExpiresAt = null;
            await userRepository.UpdateAsync(user, cancellationToken);
            return false;
        }

        var incomingTokenHash = ComputeSha256(dto.Token.Trim());
        var storedHashBytes = Convert.FromHexString(user.PasswordResetTokenHash);
        var incomingHashBytes = Convert.FromHexString(incomingTokenHash);

        if (!CryptographicOperations.FixedTimeEquals(storedHashBytes, incomingHashBytes))
        {
            logger.LogWarning("Password reset failed: token mismatch for user {UserId}", user.UserId);
            return false;
        }

        var samePasswordCheck = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.NewPassword);
        if (samePasswordCheck is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded)
        {
            logger.LogWarning("Password reset rejected: new password matches current password for user {UserId}", user.UserId);
            throw new ArgumentException(AuthConstants.ErrorMessages.SamePasswordNotAllowed, nameof(dto));
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetTokenExpiresAt = null;

        await userRepository.UpdateAsync(user, cancellationToken);
        logger.LogInformation("Password reset succeeded for user {UserId}", user.UserId);
        return true;
    }

    public async Task<UserResponseDto?> GetByIdAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : MapToResponseDto(user);
    }

    private static UserResponseDto MapToResponseDto(User user) =>
        new(user.UserId, user.Name, user.Email, user.Role, user.DepartmentId);

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}