using System.ComponentModel.DataAnnotations;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Dtos;

// DTO = Data Transfer Object. These classes describe exactly what the API
// sends and receives, so the database model is never exposed directly.
// The [attributes] are validation rules: if they fail, [ApiController]
// automatically answers with 400 Bad Request.

// What the API returns for a task.
public class TaskDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public bool IsDone { get; set; }
    public DateTime CreatedAt { get; set; }

    public static TaskDto FromModel(TaskItem task)
    {
        return new TaskDto
        {
            Id = task.Id,
            UserId = task.UserId,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            IsDone = task.IsDone,
            CreatedAt = task.CreatedAt
        };
    }
}

// Body of POST /api/tasks
public class CreateTaskDto
{
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive number.")]
    public int UserId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; set; } = Priority.Medium;
}

// Body of PUT /api/tasks/{id} (replaces all editable fields)
public class UpdateTaskDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; set; } = Priority.Medium;

    public bool IsDone { get; set; }
}

// Body of PATCH /api/tasks/{id}/status (changes only one field)
public class UpdateTaskStatusDto
{
    // bool? + [Required] means the client must send true or false explicitly.
    [Required]
    public bool? IsDone { get; set; }
}
