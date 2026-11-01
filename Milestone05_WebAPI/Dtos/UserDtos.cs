using System.ComponentModel.DataAnnotations;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Dtos;

// What the API returns for a user.
// Notice: there is NO PasswordHash here. This is one of the main reasons to use DTOs.
public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public static UserDto FromModel(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };
    }
}

// Body of POST /api/users
public class CreateUserDto
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    [RegularExpression("^[a-zA-Z0-9]+$", ErrorMessage = "Username can contain only letters and digits.")]
    public string Username { get; set; } = "";

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = "";
}
