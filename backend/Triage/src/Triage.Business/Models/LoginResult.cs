namespace Triage.Business.Models;

public enum LoginStatus { Success, UserNotFound, InvalidStoredHash, WrongPassword }

public record LoginResult(LoginStatus Status, LoginResponse? Response = null);