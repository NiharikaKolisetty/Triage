using Triage.Application.DTOs;

namespace Triage.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAt) CreateToken(UserResponseDto user);
}