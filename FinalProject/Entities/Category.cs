namespace FinalProject.Entities;

// NEW in the final version: a user can group tasks into categories ("School", "Home", ...).
// Every category belongs to one user, and one category can contain many tasks.
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int UserId { get; set; }          // foreign key -> Users.Id (the owner)
    public User? User { get; set; }

    public List<TaskItem> Tasks { get; set; } = new();
}
