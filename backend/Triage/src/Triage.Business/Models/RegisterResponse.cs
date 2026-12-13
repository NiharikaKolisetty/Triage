namespace Triage.Business.Models;

public class RegisterResponse
{
    public int UserId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
}