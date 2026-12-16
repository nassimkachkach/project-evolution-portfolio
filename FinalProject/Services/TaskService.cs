using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;

namespace FinalProject.Services;

public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetMyTasksAsync(TaskQueryDto query);
    Task<TaskDto> GetByIdAsync(int id);
    Task<TaskDto> CreateAsync(CreateTaskDto dto);
    Task<TaskDto> UpdateAsync(int id, UpdateTaskDto dto);
    Task<TaskDto> UpdateStatusAsync(int id, UpdateTaskStatusDto dto);
    Task DeleteAsync(int id);
}

// Business rules for tasks (the same job as TaskService in Milestones 03-04):
// - every task belongs to the logged-in user;
// - a user can only read and change their OWN tasks (ownership rule);
// - validation that needs the database or "today" (category, due date).
public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly ICategoryRepository _categories;
    private readonly ICurrentUserService _currentUser;

    public TaskService(ITaskRepository tasks, ICategoryRepository categories, ICurrentUserService currentUser)
    {
        _tasks = tasks;
        _categories = categories;
        _currentUser = currentUser;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private static readonly string[] AllowedSortBy = { "createdat", "duedate", "priority", "title" };
    private static readonly string[] AllowedSortDirection = { "asc", "desc" };

    public async Task<PagedResult<TaskDto>> GetMyTasksAsync(TaskQueryDto query)
    {
        query.SortBy = string.IsNullOrWhiteSpace(query.SortBy) ? "createdat" : query.SortBy.Trim().ToLowerInvariant();
        query.SortDirection = string.IsNullOrWhiteSpace(query.SortDirection) ? "desc" : query.SortDirection.Trim().ToLowerInvariant();

        if (!AllowedSortBy.Contains(query.SortBy))
        {
            throw new ValidationException(nameof(query.SortBy), "SortBy must be createdAt, dueDate, priority or title.");
        }

        if (!AllowedSortDirection.Contains(query.SortDirection))
        {
            throw new ValidationException(nameof(query.SortDirection), "SortDirection must be asc or desc.");
        }

        (List<TaskItem> items, int totalCount) = await _tasks.GetPageForUserAsync(_currentUser.UserId, query, Today);

        return new PagedResult<TaskDto>
        {
            Items = items.Select(t => TaskDto.FromEntity(t, Today)).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<TaskDto> GetByIdAsync(int id)
    {
        TaskItem task = await GetOwnedTaskAsync(id);
        return TaskDto.FromEntity(task, Today);
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
    {
        string title = ValidateTitle(dto.Title);

        if (dto.DueDate != null && dto.DueDate < Today)
        {
            throw new ValidationException(nameof(dto.DueDate), "Due date can not be in the past.");
        }

        Category? category = await GetOwnedCategoryOrNullAsync(dto.CategoryId);

        TaskItem task = new TaskItem
        {
            UserId = _currentUser.UserId,      // the owner comes from the token, not from the request
            Title = title,
            Description = dto.Description?.Trim() ?? "",
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            IsDone = false,
            CreatedAt = DateTime.UtcNow,
            Category = category
        };

        await _tasks.AddAsync(task);
        return TaskDto.FromEntity(task, Today);
    }

    public async Task<TaskDto> UpdateAsync(int id, UpdateTaskDto dto)
    {
        TaskItem task = await GetOwnedTaskAsync(id);
        string title = ValidateTitle(dto.Title);

        // An old task may already have a past due date; only a NEW past date is an error.
        if (dto.DueDate != null && dto.DueDate != task.DueDate && dto.DueDate < Today)
        {
            throw new ValidationException(nameof(dto.DueDate), "Due date can not be in the past.");
        }

        task.Title = title;
        task.Description = dto.Description?.Trim() ?? "";
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.Category = await GetOwnedCategoryOrNullAsync(dto.CategoryId);
        task.CategoryId = task.Category?.Id;
        SetDone(task, dto.IsDone!.Value);

        await _tasks.UpdateAsync(task);
        return TaskDto.FromEntity(task, Today);
    }

    public async Task<TaskDto> UpdateStatusAsync(int id, UpdateTaskStatusDto dto)
    {
        TaskItem task = await GetOwnedTaskAsync(id);
        SetDone(task, dto.IsDone!.Value);

        await _tasks.UpdateAsync(task);
        return TaskDto.FromEntity(task, Today);
    }

    public async Task DeleteAsync(int id)
    {
        TaskItem task = await GetOwnedTaskAsync(id);
        await _tasks.DeleteAsync(task);
    }

    // ---------- helpers ----------

    // The ownership rule in one place:
    // no task with this id  -> 404 Not Found
    // task of another user  -> 403 Forbidden
    private async Task<TaskItem> GetOwnedTaskAsync(int id)
    {
        TaskItem? task = await _tasks.GetByIdAsync(id);

        if (task == null)
        {
            throw new NotFoundException($"Task {id} was not found.");
        }

        if (task.UserId != _currentUser.UserId)
        {
            throw new ForbiddenException("You can not access a task of another user.");
        }

        return task;
    }

    // A task may only be put into one of the user's OWN categories.
    private async Task<Category?> GetOwnedCategoryOrNullAsync(int? categoryId)
    {
        if (categoryId == null)
        {
            return null;
        }

        Category? category = await _categories.GetByIdAsync(categoryId.Value);
        if (category == null || category.UserId != _currentUser.UserId)
        {
            throw new ValidationException("CategoryId", $"Category {categoryId} does not exist in your categories.");
        }

        return category;
    }

    private static string ValidateTitle(string title)
    {
        title = title.Trim();
        if (title.Length < 3)
        {
            throw new ValidationException("Title", "Title must have at least 3 characters (spaces do not count).");
        }

        return title;
    }

    private static void SetDone(TaskItem task, bool isDone)
    {
        if (isDone && !task.IsDone)
        {
            task.CompletedAt = DateTime.UtcNow;
        }
        else if (!isDone)
        {
            task.CompletedAt = null;
        }

        task.IsDone = isDone;
    }
}
