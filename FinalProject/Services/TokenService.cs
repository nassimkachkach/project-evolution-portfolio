using System.Security.Claims;
using System.Text;
using FinalProject.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FinalProject.Services;

// Values from the "Jwt" section of appsettings.json.
public class JwtSettings
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string Key { get; set; } = "";          // secret, at least 32 bytes for HMAC-SHA256
    public int ExpiresMinutes { get; set; } = 60;
}

// The names of the values ("claims") we put inside the token.
public static class AppClaims
{
    public const string UserId = "sub";
    public const string Username = "name";
    public const string Role = "role";
}

public record JwtToken(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    JwtToken CreateToken(User user);
}

// In Milestone 03 the "current user" was a property in AuthService (one console = one user).
// A Web API serves many users at the same time, so after login the client gets a signed
// token (JWT) and sends it with every request: "Authorization: Bearer <token>".
// The server checks the signature, so the token can not be changed by the client.
public class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public JwtToken CreateToken(User user)
    {
        DateTime expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiresMinutes);
        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(AppClaims.UserId, user.Id.ToString()),
                new Claim(AppClaims.Username, user.Username),
                new Claim(AppClaims.Role, user.Role)
            }),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        string token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new JwtToken(token, expiresAt);
    }
}
