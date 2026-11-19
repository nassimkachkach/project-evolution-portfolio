using FinalProject.Data;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Repositories;

// Data access for tasks. Only this class (and the other repositories) uses the DbContext.
// EF Core turns the LINQ below into SQL (SELECT ... WHERE ... ORDER BY, INSERT, UPDATE, DELETE).
public interface ITaskRepository
{
    Task<List<TaskItem>> GetForUserAsync(int userId);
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

    public Task<List<TaskItem>> GetForUserAsync(int userId)
    {
        return _db.Tasks
            .Include(t => t.Category)                 // JOIN Categories (for CategoryName)
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.IsDone)
            .ThenByDescending(t => t.Priority)
            .ToListAsync();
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
