using FinalProject.Data;
using FinalProject.Dtos;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Repositories;

// Data access for tasks. Only this class (and the other repositories) uses the DbContext.
// EF Core turns the LINQ below into SQL (SELECT ... WHERE ... ORDER BY, INSERT, UPDATE, DELETE).
public interface ITaskRepository
{
    Task<(List<TaskItem> Items, int TotalCount)> GetPageForUserAsync(int userId, TaskQueryDto query, DateOnly today);
    Task<TaskItem?> GetByIdAsync(int id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
}

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    // Search + filters + sorting + pagination. The query is built step by step;
    // nothing is sent to SQL Server until CountAsync / ToListAsync.
    public async Task<(List<TaskItem> Items, int TotalCount)> GetPageForUserAsync(int userId, TaskQueryDto query, DateOnly today)
    {
        IQueryable<TaskItem> tasks = _db.Tasks
            .Include(t => t.Category)                 // LEFT JOIN Categories (for CategoryName)
            .Where(t => t.UserId == userId);          // ownership: only my tasks

        // WHERE ... (filtering)
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string search = query.Search.Trim();      // becomes LIKE '%search%'
            tasks = tasks.Where(t => t.Title.Contains(search) || t.Description.Contains(search));
        }

        if (query.IsDone != null)
        {
            tasks = tasks.Where(t => t.IsDone == query.IsDone);
        }

        if (query.Priority != null)
        {
            tasks = tasks.Where(t => t.Priority == query.Priority);
        }

        if (query.CategoryId != null)
        {
            tasks = tasks.Where(t => t.CategoryId == query.CategoryId);
        }

        if (query.Overdue == true)
        {
            tasks = tasks.Where(t => !t.IsDone && t.DueDate != null && t.DueDate < today);
        }
        else if (query.Overdue == false)
        {
            tasks = tasks.Where(t => t.IsDone || t.DueDate == null || t.DueDate >= today);
        }

        int totalCount = await tasks.CountAsync();    // SELECT COUNT(*) ... (before paging)

        // ORDER BY ... (sorting). The service already checked that the values are allowed.
        bool descending = query.SortDirection == "desc";
        IOrderedQueryable<TaskItem> ordered = query.SortBy switch
        {
            "title" => descending ? tasks.OrderByDescending(t => t.Title) : tasks.OrderBy(t => t.Title),
            "priority" => descending ? tasks.OrderByDescending(t => t.Priority) : tasks.OrderBy(t => t.Priority),
            "duedate" => descending ? tasks.OrderByDescending(t => t.DueDate) : tasks.OrderBy(t => t.DueDate),
            _ => descending ? tasks.OrderByDescending(t => t.CreatedAt) : tasks.OrderBy(t => t.CreatedAt)
        };

        // OFFSET ... FETCH NEXT ... (pagination). Id as a tie-breaker keeps the pages stable.
        List<TaskItem> items = await ordered
            .ThenBy(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<TaskItem?> GetByIdAsync(int id)
    {
        return _db.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(TaskItem task)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(TaskItem task)
    {
        // The task was loaded by GetByIdAsync in the same request, so EF Core
        // already tracks it ("change tracking") and only sends an UPDATE for the changed columns.
        if (_db.Entry(task).State == EntityState.Detached)
        {
            _db.Tasks.Attach(task).State = EntityState.Modified;
        }

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(TaskItem task)
    {
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
    }
}
