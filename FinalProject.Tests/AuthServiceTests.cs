using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;
using FinalProject.Services;
using Microsoft.Extensions.Options;

namespace FinalProject.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        JwtSettings settings = new JwtSettings
        {
            Issuer = "test",
            Audience = "test",
            Key = "a-test-key-that-is-long-enough-for-hmac-sha256",
            ExpiresMinutes = 5
        };

        _service = new AuthService(
            new UserRepository(_database.Db),
            new Pbkdf2PasswordHasher(),
            new JwtTokenService(Options.Create(settings)),
            new FakeCurrentUser(0));
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Register_SavesAHash_NotThePlainPassword()
    {
        await _service.RegisterAsync(new RegisterDto { Username = "carol", Password = "Secret123" });

        User saved = _database.Db.Users.Single(u => u.Username == "carol");
        Assert.NotEqual("Secret123", saved.PasswordHash);
        Assert.DoesNotContain("Secret123", saved.PasswordHash);
        Assert.Equal(Roles.User, saved.Role);
    }

    [Fact]
    public async Task Register_SameUsernameTwice_ThrowsConflict()
    {
        await _service.RegisterAsync(new RegisterDto { Username = "carol", Password = "Secret123" });

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.RegisterAsync(new RegisterDto { Username = "carol", Password = "Other1234" }));
    }

    [Fact]
    public async Task Register_PasswordContainsUsername_ThrowsValidation()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.RegisterAsync(new RegisterDto { Username = "carol", Password = "carol12345" }));
    }

    [Fact]
    public async Task Login_CorrectPassword_ReturnsToken()
    {
        await _service.RegisterAsync(new RegisterDto { Username = "carol", Password = "Secret123" });

        AuthResponseDto response = await _service.LoginAsync(new LoginDto { Username = "carol", Password = "Secret123" });

        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.Equal("carol", response.User.Username);
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorized()
    {
        await _service.RegisterAsync(new RegisterDto { Username = "carol", Password = "Secret123" });

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(new LoginDto { Username = "carol", Password = "Wrong1234" }));
    }
}
