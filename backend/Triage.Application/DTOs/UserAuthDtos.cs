using System.ComponentModel.DataAnnotations;
using Triage.Core.Enums;

namespace Triage.Application.DTOs;

public record RegisterUserDto(
    [Required, StringLength(120, MinimumLength = 2)] string Name,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password
);

public record LoginUserDto(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 1)] string Password
);

public record UserResponseDto(
    int UserId,
    string Name,
    string Email,
    UserRole Role,
    int? DepartmentId
);