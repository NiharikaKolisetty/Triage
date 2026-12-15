using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Triage.Api.Common;
using Triage.Api.Models;
using Triage.Business.Interface;
using Triage.Business.Models;

namespace Triage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var model = new RegisterModel(request.Name, request.Email, request.Password);
            var response = await _authService.RegisterAsync(model, cancellationToken);

            if (response is null)
            {
                return Conflict(new ApiResponse
                {
                    Success = false,
                    Message = "Email is already registered."
                });
            }

            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "An error occurred during registration.");

            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
            {
                Success = false,
                Message = "An error occurred during registration."
            });
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var model = new LoginModel(request.Email, request.Password);
            var result = await _authService.LoginAsync(model, cancellationToken);

            if (result.Status != LoginStatus.Success)
            {
                _logger.LogWarning("Login failed: {Reason}", result.Status);

                return StatusCode(StatusCodes.Status401Unauthorized, new ApiResponse
                {
                    Success = false,
                    Message = "Invalid email or password."
                });
            }

            return StatusCode(StatusCodes.Status200OK, result.Response);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "An error occurred during login.");

            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
            {
                Success = false,
                Message = "An error occurred during login."
            });
        }
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            await _authService.ForgotPasswordAsync(request.Email, cancellationToken);

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "If the account exists, a reset token has been sent."
            });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "An error occurred during forgot password.");
            return ServerError("An error occurred during forgot password.");
        }
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var model = new ResetPasswordModel(request.Email, request.Token, request.NewPassword);
            var updated = await _authService.ResetPasswordAsync(model, cancellationToken);

            if (!updated)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid or expired token." });

            return Ok(new ApiResponse { Success = true, Message = "Password updated." });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "An error occurred during password reset.");
            return ServerError("An error occurred during password reset.");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin-test")]
    public IActionResult AdminTest() => Ok("Hello admin");

    private ObjectResult ServerError(string message) =>
        StatusCode(StatusCodes.Status500InternalServerError,
            new ApiResponse { Success = false, Message = message });
}