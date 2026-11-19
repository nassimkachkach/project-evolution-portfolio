using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;
using FinalProject.Services;

namespace FinalProject.Tests;

public class TaskServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly User _alice;
    private readonly User _bob;
    private readonly FakeCurrentUser _currentUser;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _alice = _database.AddUser("alice");
        _bob = _database.AddUser("bob");
        _currentUser = new FakeCurrentUser(_alice.Id);
        _service = new TaskService(
            new TaskRepository(_database.Db),
            new CategoryRepository(_database.Db),
            _currentUser);
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Create_UsesTheLoggedInUserAsOwner()
    {
        TaskDto created = await _service.CreateAsync(new CreateTaskDto { Title = "  Write tests  " });

        TaskItem saved = _database.Db.Tasks.Single(t => t.Id == created.Id);
        Assert.Equal(_alice.Id, saved.UserId);
        Assert.Equal("Write tests", saved.Title);        // trimmed by the service
        Assert.False(saved.IsDone);
    }

    [Fact]
    public async Task Create_DueDateInThePast_ThrowsValidationException()
    {
        CreateTaskDto dto = new CreateTaskDto { Title = "Too late", DueDate = DateOnly.FromDateTime(DateTime.Today).AddDays(-1) };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task Create_WithCategoryOfAnotherUser_ThrowsValidationException()
    {
        Category bobsCategory = new Category { Name = "Sport", UserId = _bob.Id };
        _database.Db.Categories.Add(bobsCategory);
        await _database.Db.SaveChangesAsync();

        CreateTaskDto dto = new CreateTaskDto { Title = "Sneaky task", CategoryId = bobsCategory.Id };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task GetById_TaskOfAnotherUser_ThrowsForbidden()
    {
        _currentUser.UserId = _bob.Id;
        TaskDto bobsTask = await _service.CreateAsync(new CreateTaskDto { Title = "Bob's task" });

        _currentUser.UserId = _alice.Id;

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.GetByIdAsync(bobsTask.Id));
        await Assert.ThrowsAsync<ForbiddenException>(() => _service.DeleteAsync(bobsTask.Id));
    }

    [Fact]
    public async Task GetById_MissingTask_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(12345));
    }

    [Fact]
    public async Task GetMyTasks_ReturnsOnlyMyTasks_WithPaging()
    {
        for (int i = 1; i <= 3; i++)
        {
            await _service.CreateAsync(new CreateTaskDto { Title = $"Alice task {i}" });
        }

        _currentUser.UserId = _bob.Id;
        await _service.CreateAsync(new CreateTaskDto { Title = "Bob task" });

        _currentUser.UserId = _alice.Id;
        PagedResult<TaskDto> page = await _service.GetMyTasksAsync(new TaskQueryDto { PageSize = 2, SortBy = "title", SortDirection = "asc" });

        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal(new[] { "Alice task 1", "Alice task 2" }, page.Items.Select(t => t.Title));
    }

    [Fact]
    public async Task GetMyTasks_UnknownSortBy_ThrowsValidationException()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.GetMyTasksAsync(new TaskQueryDto { SortBy = "color" }));
    }

    [Fact]
    public async Task UpdateStatus_Done_SetsCompletedAt_AndUndoClearsIt()
    {
        TaskDto task = await _service.CreateAsync(new CreateTaskDto { Title = "Finish" });

        TaskDto done = await _service.UpdateStatusAsync(task.Id, new UpdateTaskStatusDto { IsDone = true });
        Assert.True(done.IsDone);
        Assert.NotNull(done.CompletedAt);

        TaskDto undone = await _service.UpdateStatusAsync(task.Id, new UpdateTaskStatusDto { IsDone = false });
        Assert.False(undone.IsDone);
        Assert.Null(undone.CompletedAt);
    }
}
