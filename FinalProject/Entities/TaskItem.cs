namespace FinalProject.Entities;

// The main entity of the project. Compared to Milestone 05 it has
// a due date, a completion date, an optional category and navigation properties.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; } = Priority.Medium;
    public bool IsDone { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public int UserId { get; set; }          // foreign key -> Users.Id (the owner)
    public User? User { get; set; }

    public int? CategoryId { get; set; }     // foreign key -> Categories.Id (optional)
    public Category? Category { get; set; }

    // A task is overdue when it is not done and its due date has passed.
    public bool IsOverdue(DateOnly today) => !IsDone && DueDate != null && DueDate < today;
}
