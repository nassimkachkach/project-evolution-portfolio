using System.ComponentModel.DataAnnotations;
using FinalProject.Entities;

namespace FinalProject.Dtos;

// Body of POST /api/auth/register
public class RegisterDto
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    [RegularExpression("^[a-zA-Z0-9]+$", ErrorMessage = "Username can contain only letters and digits.")]
    public string Username { get; set; } = "";

    // Stronger than Milestone 05 (min 6): at least 8 characters with a letter and a digit.
    [Required]
    [StringLength(100, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Password must contain at least one letter and one digit.")]
    public string Password { get; set; } = "";

    // There is NO Role property: a client can never register itself as Admin.
}

// Body of POST /api/auth/login
public class LoginDto
{
    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

// Answer of a successful login. The client sends Token in the header
// "Authorization: Bearer <token>" with every protected request.
public class AuthResponseDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}

// What the API returns for a user. There is no PasswordHash here.
public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public static UserDto FromEntity(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
