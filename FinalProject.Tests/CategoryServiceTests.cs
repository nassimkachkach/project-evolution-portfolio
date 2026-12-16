using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;
using FinalProject.Services;

namespace FinalProject.Tests;

public class CategoryServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly User _alice;
    private readonly FakeCurrentUser _currentUser;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _alice = _database.AddUser("alice");
        _currentUser = new FakeCurrentUser(_alice.Id);
        _service = new CategoryService(new CategoryRepository(_database.Db), _currentUser);
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Create_DuplicateName_ThrowsConflict()
    {
        await _service.CreateAsync(new SaveCategoryDto { Name = "School" });

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.CreateAsync(new SaveCategoryDto { Name = "School" }));
    }

    [Fact]
    public async Task Update_CategoryOfAnotherUser_ThrowsForbidden()
    {
        CategoryDto category = await _service.CreateAsync(new SaveCategoryDto { Name = "School" });

        User bob = _database.AddUser("bob");
        _currentUser.UserId = bob.Id;

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.UpdateAsync(category.Id, new SaveCategoryDto { Name = "Mine now" }));
    }

    [Fact]
    public async Task Delete_KeepsTheTasks_WithoutCategory()
    {
        CategoryDto category = await _service.CreateAsync(new SaveCategoryDto { Name = "Home" });
        TaskItem task = new TaskItem { Title = "Clean", UserId = _alice.Id, CategoryId = category.Id, CreatedAt = DateTime.UtcNow };
        _database.Db.Tasks.Add(task);
        await _database.Db.SaveChangesAsync();

        await _service.DeleteAsync(category.Id);

        _database.Db.ChangeTracker.Clear();     // read the real values from the database again
        TaskItem reloaded = _database.Db.Tasks.Single(t => t.Id == task.Id);
        Assert.Null(reloaded.CategoryId);
        Assert.Empty(_database.Db.Categories);
    }
}
