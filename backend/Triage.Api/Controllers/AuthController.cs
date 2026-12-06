using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Triage.Api.Constants;
using Triage.Application.Constants;
using Triage.Application.DTOs;
using Triage.Application.Interfaces;

namespace Triage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IUserService userService,
    ITokenService tokenService,
    ILogger<AuthController> logger) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting(ApiConstants.RateLimitPolicies.AuthStrict)]
    [HttpPost("register")]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<UserResponseDto>> Register(
        [FromBody] RegisterUserDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var createdUser = await userService.RegisterAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { userId = createdUser.UserId }, createdUser);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Invalid input while registering: {Reason}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning("Registration conflict: email already registered");
            return Conflict(new { message = ex.Message });
        }
    }

    [AllowAnonymous]
    [EnableRateLimiting(ApiConstants.RateLimitPolicies.AuthStrict)]
    [HttpPost("login")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponseDto>> Login(
        [FromBody] LoginUserDto dto,
        CancellationToken cancellationToken)
    {
        var result = await userService.LoginAsync(dto, cancellationToken);
        if (!result.IsSuccess || result.User is null)
        {
            return Unauthorized(new { message = AuthConstants.ErrorMessages.InvalidCredentials });
        }

        var (token, expiresAt) = tokenService.CreateToken(result.User);
        return Ok(new AuthResponseDto(token, expiresAt, result.User));
    }

    [AllowAnonymous]
    [EnableRateLimiting(ApiConstants.RateLimitPolicies.AuthStrict)]
    [HttpPost("forgot-password")]
    [ProducesResponseType<ForgotPasswordResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ForgotPasswordResponseDto>> ForgotPassword(
        [FromBody] ForgotPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var response = await userService.ForgotPasswordAsync(dto, cancellationToken);
        return Ok(response);
    }

    [AllowAnonymous]
    [EnableRateLimiting(ApiConstants.RateLimitPolicies.AuthStrict)]
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await userService.ResetPasswordAsync(dto, cancellationToken);
            if (!updated)
            {
                return BadRequest(new { message = AuthConstants.ErrorMessages.InvalidOrExpiredResetToken });
            }

            return Ok(new { message = AuthConstants.ErrorMessages.PasswordResetSucceeded });
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Invalid password reset input: {Reason}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("users/{userId:int}")]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponseDto>> GetById(
        int userId,
        CancellationToken cancellationToken)
    {
        var callerId = User.FindFirstValue("sub");
        if (!User.IsInRole("Admin") && callerId != userId.ToString())
        {
            return Forbid();
        }

        var user = await userService.GetByIdAsync(userId, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}