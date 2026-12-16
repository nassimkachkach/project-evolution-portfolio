using System.ComponentModel.DataAnnotations;
using FinalProject.Entities;

namespace FinalProject.Dtos;

// What the API returns for a task.
// There is no UserId in the requests: the owner is always the logged-in user.
public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public bool IsDone { get; set; }
    public DateOnly? DueDate { get; set; }
    public bool IsOverdue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }

    public static TaskDto FromEntity(TaskItem task, DateOnly today)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            IsDone = task.IsDone,
            DueDate = task.DueDate,
            IsOverdue = task.IsOverdue(today),
            CreatedAt = task.CreatedAt,
            CompletedAt = task.CompletedAt,
            CategoryId = task.CategoryId,
            CategoryName = task.Category?.Name
        };
    }
}

// Body of POST /api/tasks
public class CreateTaskDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; set; } = Priority.Medium;

    // Format "2026-12-31". Optional.
    public DateOnly? DueDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a positive number.")]
    public int? CategoryId { get; set; }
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

    public DateOnly? DueDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a positive number.")]
    public int? CategoryId { get; set; }

    // bool? + [Required] means the client must send true or false explicitly.
    [Required]
    public bool? IsDone { get; set; }
}

// Query string of GET /api/tasks, for example:
// /api/tasks?search=project&isDone=false&priority=High&sortBy=dueDate&sortDirection=asc&page=1&pageSize=5
public class TaskQueryDto
{
    // Searches in the title and the description.
    [StringLength(100)]
    public string? Search { get; set; }

    // Filters (all optional, they can be combined).
    public bool? IsDone { get; set; }
    public Priority? Priority { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    public bool? Overdue { get; set; }

    // Sorting: createdAt, dueDate, priority or title; asc or desc.
    // Empty or missing means createdAt / desc (newest first).
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }

    // Pagination.
    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 50)]
    public int PageSize { get; set; } = 10;
}

// One page of results + the information a client needs to show page numbers.
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

// Body of PATCH /api/tasks/{id}/status (changes only one field)
public class UpdateTaskStatusDto
{
    [Required]
    public bool? IsDone { get; set; }
}
