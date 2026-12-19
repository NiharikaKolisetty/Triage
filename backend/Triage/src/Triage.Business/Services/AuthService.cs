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

namespace Triage.Business.Services
{
    /// <summary>
    /// Implements registration, login and password recovery.
    /// Contains the business rules only; it returns results and statuses, never HTTP responses.
    /// </summary>
    public class AuthService : IAuthService
    {
        private const int ResetTokenLifetimeMinutes = 15;

        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IEmailSender _emailSender;
        private readonly JwtOptions _jwtOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthService"/> class.
        /// </summary>
        /// <param name="userRepository">The repository used to read and save users.</param>
        /// <param name="passwordHasher">The hasher used to hash and verify passwords.</param>
        /// <param name="emailSender">The sender used to deliver password reset emails.</param>
        /// <param name="jwtOptions">The JWT configuration (issuer, audience, key and lifetime).</param>
        /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the JWT signing key is not configured.</exception>
        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            IEmailSender emailSender,
            IOptions<JwtOptions> jwtOptions)
        {
            this._userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            this._passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            this._emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            this._jwtOptions = jwtOptions?.Value ?? throw new ArgumentNullException(nameof(jwtOptions));

            if (string.IsNullOrWhiteSpace(this._jwtOptions.Key))
            {
                throw new InvalidOperationException("The JWT signing key is not configured.");
            }
        }

        /// <summary>
        /// Registers a new user with the <see cref="UserRoles.Customer"/> role.
        /// The email is normalized and the password is hashed before the user is saved.
        /// </summary>
        /// <param name="model">The registration details (name, email and plain-text password).</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// The created user's details, or <c>null</c> when the email is already registered.
        /// </returns>
        public async Task<RegisterResponse?> RegisterAsync(RegisterModel model, CancellationToken cancellationToken)
        {
            var email = Normalize(model.Email);

            var existingUser = await this._userRepository.GetByEmailAsync(email, cancellationToken);
            if (existingUser is not null)
            {
                return null;
            }

            var user = new User
            {
                Name = model.Name?.Trim(),
                Email = email,
                Role = UserRoles.Customer,
                DepartmentId = null
            };
            user.Password = this._passwordHasher.HashPassword(user, model.Password);

            var createdUser = await this._userRepository.AddAsync(user, cancellationToken);

            return new RegisterResponse
            {
                UserId = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email,
                Role = createdUser.Role
            };
        }

        /// <summary>
        /// Verifies a user's credentials and, when they are valid, issues a signed JWT.
        /// </summary>
        /// <param name="model">The login credentials (email and plain-text password).</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="LoginResult"/> whose status is <see cref="LoginStatus.Success"/> with the token details,
        /// or <see cref="LoginStatus.UserNotFound"/>, <see cref="LoginStatus.InvalidStoredHash"/>
        /// or <see cref="LoginStatus.WrongPassword"/> without a response.
        /// </returns>
        public async Task<LoginResult> LoginAsync(LoginModel model, CancellationToken cancellationToken)
        {
            var user = await this._userRepository.GetByEmailAsync(Normalize(model.Email), cancellationToken);
            if (user is null)
            {
                return new LoginResult(LoginStatus.UserNotFound);
            }

            PasswordVerificationResult verification;
            try
            {
                verification = this._passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);
            }
            catch (FormatException)
            {
                return new LoginResult(LoginStatus.InvalidStoredHash);
            }

            if (verification == PasswordVerificationResult.Failed)
            {
                return new LoginResult(LoginStatus.WrongPassword);
            }

            var expiresAt = DateTime.UtcNow.AddMinutes(this._jwtOptions.ExpirationMinutes);

            return new LoginResult(LoginStatus.Success, new LoginResponse
            {
                Token = this.CreateToken(user, expiresAt),
                ExpiresAt = expiresAt,
                UserId = user.Id,
                Email = user.Email,
                Role = user.Role
            });
        }

        /// <summary>
        /// Starts the password reset process. A random token is generated, only its hash is stored
        /// with an expiry time, and the plain token is emailed to the user.
        /// Nothing happens when the account does not exist, so the caller cannot tell whether it does.
        /// </summary>
        /// <param name="email">The email address of the account.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when the token has been saved and the email has been sent.</returns>
        public async Task ForgotPasswordAsync(string email, CancellationToken cancellationToken)
        {
            var user = await this._userRepository.GetByEmailAsync(Normalize(email), cancellationToken);
            if (user is null)
            {
                return; // do not reveal whether the account exists
            }

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            user.PasswordResetTokenHash = HashToken(token);
            user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(ResetTokenLifetimeMinutes);
            await this._userRepository.UpdateAsync(user, cancellationToken);

            await this._emailSender.SendPasswordResetAsync(user.Email, token, cancellationToken);
        }

        /// <summary>
        /// Sets a new password when the supplied reset token is valid and has not expired.
        /// The token can be used only once; it is cleared after a successful reset.
        /// </summary>
        /// <param name="model">The email, reset token and new plain-text password.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// <c>true</c> when the password was changed; <c>false</c> when the user does not exist
        /// or the token is wrong or expired.
        /// </returns>
        public async Task<bool> ResetPasswordAsync(ResetPasswordModel model, CancellationToken cancellationToken)
        {
            var user = await this._userRepository.GetByEmailAsync(Normalize(model.Email), cancellationToken);

            if (user is null
                || user.PasswordResetTokenExpiresAt is null
                || user.PasswordResetTokenExpiresAt < DateTime.UtcNow
                || !TokenMatches(user.PasswordResetTokenHash, model.Token.Trim()))
            {
                return false;
            }

            user.Password = this._passwordHasher.HashPassword(user, model.NewPassword);
            user.PasswordResetTokenHash = null;        // token works only once
            user.PasswordResetTokenExpiresAt = null;
            await this._userRepository.UpdateAsync(user, cancellationToken);

            return true;
        }

        /// <summary>
        /// Trims and lower-cases an email address so lookups are consistent.
        /// </summary>
        /// <param name="email">The email address to normalize.</param>
        /// <returns>The normalized email address.</returns>
        private static string Normalize(string email) => email.Trim().ToLowerInvariant();

        /// <summary>
        /// Computes the SHA-256 hash of a reset token. Only this hash is stored, never the token itself.
        /// </summary>
        /// <param name="token">The plain-text reset token.</param>
        /// <returns>The hash as an upper-case hexadecimal string.</returns>
        private static string HashToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        /// <summary>
        /// Compares a supplied token with the stored hash in constant time,
        /// so the comparison time does not reveal how much of the value matched.
        /// </summary>
        /// <param name="storedHash">The stored token hash, or <c>null</c> when no reset was requested.</param>
        /// <param name="token">The plain-text token supplied by the user.</param>
        /// <returns><c>true</c> when the token matches the stored hash; otherwise <c>false</c>.</returns>
        private static bool TokenMatches(string? storedHash, string token)
        {
            if (storedHash is null)
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(storedHash),
                Encoding.UTF8.GetBytes(HashToken(token)));
        }

        /// <summary>
        /// Creates a signed JWT for the user. The token contains the user's id, email and role,
        /// plus the department id when the user belongs to a department.
        /// </summary>
        /// <param name="user">The user the token is issued for.</param>
        /// <param name="expiresAt">The UTC time when the token expires.</param>
        /// <returns>The serialized JWT.</returns>
        private string CreateToken(User user, DateTime expiresAt)
        {
            var claims = new List<Claim>
            {
                new("sub", user.Id.ToString()),
                new("email", user.Email),
                new("role", user.Role)
            };

            if (user.DepartmentId is not null)
            {
                claims.Add(new Claim("DepartmentId", user.DepartmentId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this._jwtOptions.Key));

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = this._jwtOptions.Issuer,
                Audience = this._jwtOptions.Audience,
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }
    }
}