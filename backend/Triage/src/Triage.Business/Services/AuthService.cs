using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Triage.Business.Interface;
using Triage.Business.Models;
using Triage.Domain.Constants;
using Triage.Domain.Models;
using Triage.Repository.Interface;

namespace Triage.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IEmailSender _emailSender;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IEmailSender emailSender,
        IOptions<JwtOptions> jwtOptions)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<RegisterResponse?> RegisterAsync(RegisterModel model, CancellationToken cancellationToken)
    {
        var email = Normalize(model.Email);

        var existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (existingUser is not null)
            return null;

        var user = new User
        {
            Name = model.Name?.Trim(),
            Email = email,
            Role = UserRoles.Customer,
            DepartmentId = null
        };
        user.Password = _passwordHasher.HashPassword(user, model.Password);

        var createdUser = await _userRepository.AddAsync(user, cancellationToken);

        return new RegisterResponse
        {
            UserId = createdUser.Id,
            Name = createdUser.Name,
            Email = createdUser.Email,
            Role = createdUser.Role
        };
    }

    public async Task<LoginResult> LoginAsync(LoginModel model, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(Normalize(model.Email), cancellationToken);
        if (user is null)
            return new LoginResult(LoginStatus.UserNotFound);

        PasswordVerificationResult verification;
        try
        {
            verification = _passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);
        }
        catch (FormatException)
        {
            return new LoginResult(LoginStatus.InvalidStoredHash);
        }

        if (verification == PasswordVerificationResult.Failed)
            return new LoginResult(LoginStatus.WrongPassword);

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes);

        return new LoginResult(LoginStatus.Success, new LoginResponse
        {
            Token = CreateToken(user, expiresAt),
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email,
            Role = user.Role
        });
    }

    public async Task ForgotPasswordAsync(string email, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(Normalize(email), cancellationToken);
        if (user is null)
            return;   // do not reveal whether the account exists

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        user.PasswordResetTokenHash = HashToken(token);
        user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);
        await _userRepository.UpdateAsync(user, cancellationToken);

        await _emailSender.SendPasswordResetAsync(user.Email, token, cancellationToken);
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordModel model, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(Normalize(model.Email), cancellationToken);

        if (user is null
            || user.PasswordResetTokenHash != HashToken(model.Token.Trim())
            || user.PasswordResetTokenExpiresAt is null
            || user.PasswordResetTokenExpiresAt < DateTime.UtcNow)
        {
            return false;
        }

        user.Password = _passwordHasher.HashPassword(user, model.NewPassword);
        user.PasswordResetTokenHash = null;        // token works only once
        user.PasswordResetTokenExpiresAt = null;
        await _userRepository.UpdateAsync(user, cancellationToken);

        return true;
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private string CreateToken(User user, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("email", user.Email),
            new("role", user.Role)
        };

        if (user.DepartmentId is not null)
            claims.Add(new Claim("DepartmentId", user.DepartmentId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwtOptions.Issuer,
            Audience = _jwtOptions.Audience,
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}