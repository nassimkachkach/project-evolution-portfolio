using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;

namespace FinalProject.Services;

public interface IAuthService
{
    Task<UserDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<UserDto> GetCurrentUserAsync();
}

// Register and login logic. Moved here from the controller of Milestone 05,
// so the controller only receives the request and returns the answer.
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUserService _currentUser;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ICurrentUserService currentUser)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _currentUser = currentUser;
    }

    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        string username = dto.Username.Trim();

        // Rules that the DTO attributes can not check:
        if (dto.Password.Contains(username, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException(nameof(dto.Password), "Password must not contain the username.");
        }

        if (await _users.UsernameExistsAsync(username))
        {
            throw new ConflictException("This username is already taken.");
        }

        User user = new User
        {
            Username = username,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = Roles.User,                 // never taken from the request
            CreatedAt = DateTime.UtcNow
        };

        await _users.AddAsync(user);
        return UserDto.FromEntity(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        User? user = await _users.GetByUsernameAsync(dto.Username.Trim());

        // Same message for "no such user" and "wrong password",
        // so an attacker can not find out which usernames exist.
        if (user == null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Wrong username or password.");
        }

        JwtToken token = _tokenService.CreateToken(user);

        return new AuthResponseDto
        {
            Token = token.Token,
            ExpiresAt = token.ExpiresAt,
            User = UserDto.FromEntity(user)
        };
    }

    public async Task<UserDto> GetCurrentUserAsync()
    {
        User? user = await _users.GetByIdAsync(_currentUser.UserId);
        if (user == null)
        {
            // The token is valid, but the account does not exist any more.
            throw new UnauthorizedException("This account no longer exists.");
        }

        return UserDto.FromEntity(user);
    }
}
