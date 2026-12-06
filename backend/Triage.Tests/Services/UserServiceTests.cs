using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Triage.Application.Constants;
using Triage.Application.DTOs;
using Triage.Application.Interfaces;
using Triage.Application.Services;
using Triage.Core.Entities;
using Triage.Core.Enums;

namespace Triage.Tests.Services;

[TestClass]
public sealed class UserServiceTests
{
    private const string Email = "alice@gmail.com";
    private const string Password = "Str0ng!Pass1";
    private const string NewPassword = "N3w!Password9";

    // A known 64-char reset token and its SHA-256 hash (uppercase hex), as the service stores it.
    private const string ResetToken = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";
    private const string ResetTokenHash = "0EA37C243F60974B0D54C6B2D76CECE3F4C742492CCE48EAF81F357931D6D69E";

    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IEmailSender> _emailSender = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(_userRepository.Object, _emailSender.Object, NullLogger<UserService>.Instance);
    }

    // Builds a stored user whose password is "Str0ng!Pass1".
    private static User CreateUser(string? resetTokenHash = null, DateTimeOffset? resetTokenExpiresAt = null)
    {
        var user = new User
        {
            UserId = 1,
            Name = "Alice",
            Email = Email,
            Role = UserRole.Customer,
            PasswordResetTokenHash = resetTokenHash,
            PasswordResetTokenExpiresAt = resetTokenExpiresAt
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, Password);
        return user;
    }

    private static string Sha256Hex(string input) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input)));

    // ================= Register =================

    [TestMethod]
    public async Task Register_ValidInput_CreatesCustomerWithHashedPassword()
    {
        // Arrange
        _userRepository
            .Setup(r => r.ExistsByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        User? savedUser = null;
        _userRepository
            .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((user, _) => savedUser = user)
            .Returns(Task.CompletedTask);
        var dto = new RegisterUserDto("Alice", "alice@gmail.com", "Str0ng!Pass1");

        // Act
        var result = await _sut.RegisterAsync(dto, Ct);

        // Assert
        Assert.AreEqual("alice@gmail.com", result.Email);
        Assert.AreEqual("Alice", result.Name);
        Assert.AreEqual(UserRole.Customer, result.Role);
        Assert.IsNotNull(savedUser);
        Assert.AreNotEqual("Str0ng!Pass1", savedUser.PasswordHash);
        var verify = new PasswordHasher<User>().VerifyHashedPassword(savedUser, savedUser.PasswordHash, "Str0ng!Pass1");
        Assert.AreEqual(PasswordVerificationResult.Success, verify);
        _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task Register_EmailWithSpacesAndUppercase_IsNormalized()
    {
        // Arrange
        User? savedUser = null;
        _userRepository
            .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((user, _) => savedUser = user)
            .Returns(Task.CompletedTask);
        var dto = new RegisterUserDto("Alice", "  Alice@GMAIL.com ", "Str0ng!Pass1");

        // Act
        await _sut.RegisterAsync(dto, Ct);

        // Assert
        Assert.IsNotNull(savedUser);
        Assert.AreEqual("alice@gmail.com", savedUser.Email);
    }

    [TestMethod]
    public async Task Register_NoName_UsesEmailLocalPart()
    {
        // Arrange
        var dto = new RegisterUserDto(null, "alice@gmail.com", "Str0ng!Pass1");

        // Act
        var result = await _sut.RegisterAsync(dto, Ct);

        // Assert
        Assert.AreEqual("alice", result.Name);
    }

    [TestMethod]
    public async Task Register_DuplicateEmail_Throws()
    {
        // Arrange
        _userRepository
            .Setup(r => r.ExistsByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var dto = new RegisterUserDto("Other", "alice@gmail.com", "Str0ng!Pass1");

        // Act
        async Task Act() => await _sut.RegisterAsync(dto, Ct);

        // Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(Act);
        _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task Register_WhitespacePassword_Throws()
    {
        // Arrange
        var dto = new RegisterUserDto("Alice", "alice@gmail.com", "     ");

        // Act
        async Task Act() => await _sut.RegisterAsync(dto, Ct);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(Act);
        _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ================= Login =================

    [TestMethod]
    public async Task Login_CorrectCredentials_Succeeds()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser());
        var dto = new LoginUserDto("alice@gmail.com", "Str0ng!Pass1");

        // Act
        var result = await _sut.LoginAsync(dto, Ct);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.User);
        Assert.AreEqual("alice@gmail.com", result.User.Email);
    }

    [TestMethod]
    public async Task Login_EmailInDifferentCase_Succeeds()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser());
        var dto = new LoginUserDto("  ALICE@Gmail.com ", "Str0ng!Pass1");

        // Act
        var result = await _sut.LoginAsync(dto, Ct);

        // Assert
        Assert.IsTrue(result.IsSuccess);
    }

    [TestMethod]
    public async Task Login_WrongPassword_Fails()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser());
        var dto = new LoginUserDto("alice@gmail.com", "Wrong!Pass1");

        // Act
        var result = await _sut.LoginAsync(dto, Ct);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNull(result.User);
    }

    [TestMethod]
    public async Task Login_UnknownEmail_Fails()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("nobody@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var dto = new LoginUserDto("nobody@gmail.com", "Str0ng!Pass1");

        // Act
        var result = await _sut.LoginAsync(dto, Ct);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNull(result.User);
    }

    // ================= Forgot password =================

    [TestMethod]
    public async Task ForgotPassword_KnownEmail_SendsEmailAndStoresOnlyTheHash()
    {
        // Arrange
        var user = CreateUser();
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        string? sentToken = null;
        _emailSender
            .Setup(s => s.SendPasswordResetEmailAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Callback<string, string, string, int, CancellationToken>((_, _, token, _, _) => sentToken = token)
            .Returns(Task.CompletedTask);

        // Act
        await _sut.ForgotPasswordAsync(new ForgotPasswordDto("alice@gmail.com"), Ct);

        // Assert
        _emailSender.Verify(s => s.SendPasswordResetEmailAsync(
            "alice@gmail.com", "Alice", It.IsAny<string>(), 15, It.IsAny<CancellationToken>()), Times.Once);
        Assert.IsNotNull(sentToken);
        Assert.AreEqual(64, sentToken.Length);
        Assert.AreNotEqual(sentToken, user.PasswordResetTokenHash);   // never store the raw token
        Assert.AreEqual(Sha256Hex(sentToken), user.PasswordResetTokenHash);
        _userRepository.Verify(r => r.UpdateAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ForgotPassword_KnownEmail_SetsExpiryAboutFifteenMinutesAhead()
    {
        // Arrange
        var user = CreateUser();
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _sut.ForgotPasswordAsync(new ForgotPasswordDto("alice@gmail.com"), Ct);

        // Assert
        Assert.IsNotNull(user.PasswordResetTokenExpiresAt);
        Assert.IsTrue(user.PasswordResetTokenExpiresAt > DateTimeOffset.UtcNow.AddMinutes(14));
        Assert.IsTrue(user.PasswordResetTokenExpiresAt <= DateTimeOffset.UtcNow.AddMinutes(15));
    }

    [TestMethod]
    public async Task ForgotPassword_UnknownEmail_SendsNothing()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("nobody@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        await _sut.ForgotPasswordAsync(new ForgotPasswordDto("nobody@gmail.com"), Ct);

        // Assert
        _emailSender.Verify(s => s.SendPasswordResetEmailAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _userRepository.Verify(r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task ForgotPassword_KnownAndUnknownEmail_ReturnIdenticalResponse()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser());
        _userRepository
            .Setup(r => r.GetByEmailAsync("nobody@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var known = await _sut.ForgotPasswordAsync(new ForgotPasswordDto("alice@gmail.com"), Ct);
        var unknown = await _sut.ForgotPasswordAsync(new ForgotPasswordDto("nobody@gmail.com"), Ct);

        // Assert: callers must not be able to tell which emails are registered
        Assert.AreEqual(known.Message, unknown.Message);
        Assert.AreEqual(AuthConstants.ErrorMessages.ResetRequestAccepted, known.Message);
        Assert.IsNull(known.ResetToken);
        Assert.IsNull(unknown.ResetToken);
    }

    // ================= Reset password =================

    [TestMethod]
    public async Task ResetPassword_ValidToken_ChangesPasswordAndClearsToken()
    {
        // Arrange
        var user = CreateUser(ResetTokenHash, DateTimeOffset.UtcNow.AddMinutes(10));
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var dto = new ResetPasswordDto("alice@gmail.com", ResetToken, "N3w!Password9");

        // Act
        var result = await _sut.ResetPasswordAsync(dto, Ct);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNull(user.PasswordResetTokenHash);
        Assert.IsNull(user.PasswordResetTokenExpiresAt);
        var hasher = new PasswordHasher<User>();
        Assert.AreEqual(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(user, user.PasswordHash, "N3w!Password9"));
        Assert.AreEqual(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(user, user.PasswordHash, "Str0ng!Pass1"));
        _userRepository.Verify(r => r.UpdateAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ResetPassword_TokenUsedTwice_SecondAttemptFails()
    {
        // Arrange
        var user = CreateUser(ResetTokenHash, DateTimeOffset.UtcNow.AddMinutes(10));
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var first = await _sut.ResetPasswordAsync(new ResetPasswordDto("alice@gmail.com", ResetToken, "N3w!Password9"), Ct);
        var second = await _sut.ResetPasswordAsync(new ResetPasswordDto("alice@gmail.com", ResetToken, "An0ther!Pass2"), Ct);

        // Assert
        Assert.IsTrue(first);
        Assert.IsFalse(second);
    }

    [TestMethod]
    public async Task ResetPassword_WrongToken_ReturnsFalseAndKeepsOldPassword()
    {
        // Arrange
        var user = CreateUser(ResetTokenHash, DateTimeOffset.UtcNow.AddMinutes(10));
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var wrongToken = new string('F', 64);

        // Act
        var result = await _sut.ResetPasswordAsync(new ResetPasswordDto("alice@gmail.com", wrongToken, "N3w!Password9"), Ct);

        // Assert
        Assert.IsFalse(result);
        var verify = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, "Str0ng!Pass1");
        Assert.AreEqual(PasswordVerificationResult.Success, verify);
        _userRepository.Verify(r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task ResetPassword_ExpiredToken_ReturnsFalseAndClearsToken()
    {
        // Arrange
        var user = CreateUser(ResetTokenHash, DateTimeOffset.UtcNow.AddMinutes(-1));
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _sut.ResetPasswordAsync(new ResetPasswordDto("alice@gmail.com", ResetToken, "N3w!Password9"), Ct);

        // Assert
        Assert.IsFalse(result);
        Assert.IsNull(user.PasswordResetTokenHash);
        Assert.IsNull(user.PasswordResetTokenExpiresAt);
        _userRepository.Verify(r => r.UpdateAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ResetPassword_NewPasswordSameAsCurrent_Throws()
    {
        // Arrange
        var user = CreateUser(ResetTokenHash, DateTimeOffset.UtcNow.AddMinutes(10));
        _userRepository
            .Setup(r => r.GetByEmailAsync("alice@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var dto = new ResetPasswordDto("alice@gmail.com", ResetToken, "Str0ng!Pass1");

        // Act
        async Task Act() => await _sut.ResetPasswordAsync(dto, Ct);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(Act);
        _userRepository.Verify(r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task ResetPassword_UnknownEmail_ReturnsFalse()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByEmailAsync("nobody@gmail.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var dto = new ResetPasswordDto("nobody@gmail.com", ResetToken, "N3w!Password9");

        // Act
        var result = await _sut.ResetPasswordAsync(dto, Ct);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task ResetPassword_WhitespaceToken_Throws()
    {
        // Arrange
        var dto = new ResetPasswordDto("alice@gmail.com", "   ", "N3w!Password9");

        // Act
        async Task Act() => await _sut.ResetPasswordAsync(dto, Ct);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(Act);
    }

    [TestMethod]
    public async Task ResetPassword_WhitespaceNewPassword_Throws()
    {
        // Arrange
        var dto = new ResetPasswordDto("alice@gmail.com", ResetToken, "   ");

        // Act
        async Task Act() => await _sut.ResetPasswordAsync(dto, Ct);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(Act);
    }

    // ================= GetById =================

    [TestMethod]
    public async Task GetById_ExistingUser_ReturnsUser()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser());

        // Act
        var result = await _sut.GetByIdAsync(1, Ct);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.UserId);
        Assert.AreEqual("alice@gmail.com", result.Email);
    }

    [TestMethod]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        // Arrange
        _userRepository
            .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _sut.GetByIdAsync(999, Ct);

        // Assert
        Assert.IsNull(result);
    }
}