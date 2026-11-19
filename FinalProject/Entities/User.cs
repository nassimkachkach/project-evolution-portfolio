namespace FinalProject.Entities;

// A person who can log in. One user has many categories and many tasks.
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";

    // Never the real password: "iterations.salt.hash" made by Pbkdf2PasswordHasher.
    public string PasswordHash { get; set; } = "";

    // "User" or "Admin" (see Roles). New accounts are always "User".
    public string Role { get; set; } = Roles.User;

    public DateTime CreatedAt { get; set; }

    // Navigation properties: EF Core fills them from the foreign keys.
    public List<Category> Categories { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
}

public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
