using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Triage.Api.Common;
using Triage.Api.Models;
using Triage.Business.Interface;
using Triage.Business.Models;

namespace Triage.Api.Controllers
{
    /// <summary>
    /// Handles registration, login and password recovery.
    /// </summary>
    [ApiController]
    [Route(ConstantValues.ControllerRoute)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<ForgotPasswordRequest> _forgotPasswordValidator;
        private readonly IValidator<ResetPasswordRequest> _resetPasswordValidator;
        private readonly ILogger<AuthController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="authService">The authentication business service.</param>
        /// <param name="registerValidator">Validator for register requests.</param>
        /// <param name="loginValidator">Validator for login requests.</param>
        /// <param name="forgotPasswordValidator">Validator for forgot-password requests.</param>
        /// <param name="resetPasswordValidator">Validator for reset-password requests.</param>
        /// <param name="logger">The logger.</param>
        /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
        public AuthController(
            IAuthService authService,
            IValidator<RegisterRequest> registerValidator,
            IValidator<LoginRequest> loginValidator,
            IValidator<ForgotPasswordRequest> forgotPasswordValidator,
            IValidator<ResetPasswordRequest> resetPasswordValidator,
            ILogger<AuthController> logger)
        {
            this._authService = authService ?? throw new ArgumentNullException(nameof(authService));
            this._registerValidator = registerValidator ?? throw new ArgumentNullException(nameof(registerValidator));
            this._loginValidator = loginValidator ?? throw new ArgumentNullException(nameof(loginValidator));
            this._forgotPasswordValidator = forgotPasswordValidator ?? throw new ArgumentNullException(nameof(forgotPasswordValidator));
            this._resetPasswordValidator = resetPasswordValidator ?? throw new ArgumentNullException(nameof(resetPasswordValidator));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="request">The registration details.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The created user details, or an error response.</returns>
        [HttpPost(ConstantValues.RegisterRoute)]
        [AllowAnonymous]
        [SwaggerOperation(ConstantValues.Register)]
        [SwaggerResponse(statusCode: 201, type: typeof(RegisterResponse), description: "User registered successfully.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed.")]
        [SwaggerResponse(statusCode: 409, type: typeof(ApiResponse), description: "Email is already registered.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._registerValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var model = new RegisterModel(request.Name, request.Email, request.Password);
                var response = await this._authService.RegisterAsync(model, cancellationToken);

                if (response is null)
                {
                    return Conflict(ApiResponse.Fail(ConstantValues.EmailAlreadyRegistered));
                }

                return StatusCode(StatusCodes.Status201Created, response);
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Registration request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access during registration.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.RegistrationError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.RegistrationError));
            }
        }

        /// <summary>
        /// Authenticates a user.
        /// </summary>
        /// <param name="request">The login credentials.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The login response, or an error response.</returns>
        [HttpPost(ConstantValues.LoginRoute)]
        [AllowAnonymous]
        [SwaggerOperation(ConstantValues.Login)]
        [SwaggerResponse(statusCode: 200, type: typeof(LoginResponse), description: "Login successful.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed.")]
        [SwaggerResponse(statusCode: 401, type: typeof(ApiResponse), description: "Invalid email or password.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._loginValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var model = new LoginModel(request.Email, request.Password);
                var result = await this._authService.LoginAsync(model, cancellationToken);

                if (result.Status != LoginStatus.Success)
                {
                    this._logger.LogWarning("Login failed: {Reason}", result.Status);
                    return StatusCode(StatusCodes.Status401Unauthorized, ApiResponse.Fail(ConstantValues.InvalidCredentials));
                }

                return Ok(result.Response);
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Login request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access during login.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.LoginError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.LoginError));
            }
        }

        /// <summary>
        /// Starts the password reset process by sending a reset token.
        /// </summary>
        /// <param name="request">The account email.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A generic confirmation so account existence is not revealed.</returns>
        [HttpPost(ConstantValues.ForgotPasswordRoute)]
        [AllowAnonymous]
        [SwaggerOperation(ConstantValues.ForgotPassword)]
        [SwaggerResponse(statusCode: 200, type: typeof(ApiResponse), description: "Reset token sent if the account exists.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._forgotPasswordValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                await this._authService.ForgotPasswordAsync(request.Email, cancellationToken);

                return Ok(ApiResponse.Ok(ConstantValues.ForgotPasswordSent));
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Forgot password request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access during forgot password.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.ForgotPasswordError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.ForgotPasswordError));
            }
        }

        /// <summary>
        /// Resets the password using a valid token.
        /// </summary>
        /// <param name="request">The email, token and new password.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A success message, or an error response.</returns>
        [HttpPost(ConstantValues.ResetPasswordRoute)]
        [AllowAnonymous]
        [SwaggerOperation(ConstantValues.ResetPassword)]
        [SwaggerResponse(statusCode: 200, type: typeof(ApiResponse), description: "Password updated successfully.")]
        [SwaggerResponse(statusCode: 400, type: typeof(ApiResponse), description: "Validation failed, or the token is invalid or expired.")]
        [SwaggerResponse(statusCode: 500, type: typeof(ApiResponse), description: "Unexpected server error.")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validation = await this._resetPasswordValidator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return BadRequest(validation.ToApiResponse());
                }

                var model = new ResetPasswordModel(request.Email, request.Token, request.NewPassword);
                var updated = await this._authService.ResetPasswordAsync(model, cancellationToken);

                if (!updated)
                {
                    return BadRequest(ApiResponse.Fail(ConstantValues.InvalidOrExpiredToken));
                }

                return Ok(ApiResponse.Ok(ConstantValues.PasswordUpdated));
            }
            catch (OperationCanceledException)
            {
                this._logger.LogInformation("Reset password request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._logger.LogWarning(ex, "Unauthorized access during password reset.");
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(ConstantValues.Forbidden));
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, ConstantValues.ResetPasswordError);
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.Fail(ConstantValues.ResetPasswordError));
            }
        }
    }
}
