using FinalProject.Data;
using FinalProject.Dtos;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Repositories;

public interface ICategoryRepository
{
    Task<List<CategoryDto>> GetForUserAsync(int userId);
    Task<Category?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(int userId, string name, int? exceptCategoryId = null);
    Task<(int Total, int Open)> CountTasksAsync(int categoryId);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    // A read-only list query projects straight into the DTO, so SQL only selects
    // the needed columns and counts the tasks with a sub-query (COUNT(*)).
    public Task<List<CategoryDto>> GetForUserAsync(int userId)
    {
        return _db.Categories
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                TaskCount = c.Tasks.Count(),
                OpenTaskCount = c.Tasks.Count(t => !t.IsDone)
            })
            .ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NameExistsAsync(int userId, string name, int? exceptCategoryId = null)
    {
        return _db.Categories.AnyAsync(c =>
            c.UserId == userId && c.Name == name && c.Id != exceptCategoryId);
    }

    public async Task<(int Total, int Open)> CountTasksAsync(int categoryId)
    {
        int total = await _db.Tasks.CountAsync(t => t.CategoryId == categoryId);
        int open = await _db.Tasks.CountAsync(t => t.CategoryId == categoryId && !t.IsDone);
        return (total, open);
    }

    public async Task AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        // Loaded earlier in the same request, so EF Core already tracks the change.
        if (_db.Entry(category).State == EntityState.Detached)
        {
            _db.Categories.Attach(category).State = EntityState.Modified;
        }

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        // Two steps in ONE transaction: either both happen or none.
        // 1) UPDATE Tasks SET CategoryId = NULL WHERE CategoryId = @id  (tasks are kept)
        // 2) DELETE FROM Categories WHERE Id = @id
        await using var transaction = await _db.Database.BeginTransactionAsync();

        await _db.Tasks
            .Where(t => t.CategoryId == category.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.CategoryId, (int?)null));

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        await transaction.CommitAsync();
    }
}
