using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;

namespace FinalProject.Services;

public interface IAuthService
{
    Task<UserDto> RegisterAsync(RegisterDto dto);
}

// Register and login logic. Moved here from the controller of Milestone 05,
// so the controller only receives the request and returns the answer.
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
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
}
