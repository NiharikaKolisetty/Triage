using Microsoft.AspNetCore.Mvc;
using Triage.Application.Constants;
using Triage.Application.DTOs;
using Triage.Application.Interfaces;

namespace Triage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IUserService userService,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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
            logger.LogWarning(ex, "Invalid input while registering email {Email}", dto.Email);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Conflict while registering email {Email}", dto.Email);
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponseDto>> Login(
        [FromBody] LoginUserDto dto,
        CancellationToken cancellationToken)
    {
        var result = await userService.LoginAsync(dto, cancellationToken);
        if (!result.IsSuccess || result.User is null)
        {
            return Unauthorized(new { message = AuthConstants.ErrorMessages.InvalidCredentials });
        }

        return Ok(result.User);
    }

    [HttpPost("forgot-password")]
    [ProducesResponseType<ForgotPasswordResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ForgotPasswordResponseDto>> ForgotPassword(
        [FromBody] ForgotPasswordDto dto,
        CancellationToken cancellationToken)
    {
        var response = await userService.ForgotPasswordAsync(dto, cancellationToken);
        return Ok(response);
    }

    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
            logger.LogWarning(ex, "Invalid password reset input for email {Email}", dto.Email);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("users/{userId:int}")]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponseDto>> GetById(
        int userId,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(userId, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}