using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Data;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Controllers;

// The controller replaces the console menu: every menu option is now an HTTP endpoint.
[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _tasks;
    private readonly IUserRepository _users;

    // ASP.NET Core gives us the repositories (dependency injection, see Program.cs).
    public TasksController(ITaskRepository tasks, IUserRepository users)
    {
        _tasks = tasks;
        _users = users;
    }

    // GET /api/tasks            -> all tasks
    // GET /api/tasks?userId=1   -> only the tasks of user 1
    [HttpGet]
    public ActionResult<List<TaskDto>> GetAll([FromQuery] int? userId)
    {
        List<TaskItem> tasks = userId == null ? _tasks.GetAll() : _tasks.GetByUser(userId.Value);
        return Ok(tasks.Select(TaskDto.FromModel).ToList());
    }

    // GET /api/tasks/5
    [HttpGet("{id}")]
    public ActionResult<TaskDto> GetById(int id)
    {
        TaskItem? task = _tasks.GetById(id);
        if (task == null)
        {
            return NotFound(); // 404
        }

        return Ok(TaskDto.FromModel(task)); // 200
    }

    // POST /api/tasks
    [HttpPost]
    public ActionResult<TaskDto> Create(CreateTaskDto dto)
    {
        // The DTO attributes are already checked. Here we check a rule that needs the database.
        if (_users.GetById(dto.UserId) == null)
        {
            ModelState.AddModelError(nameof(dto.UserId), $"User {dto.UserId} does not exist.");
            return ValidationProblem(ModelState); // 400
        }

        TaskItem task = new TaskItem
        {
            UserId = dto.UserId,
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? "",
            Priority = dto.Priority,
            IsDone = false,
            CreatedAt = DateTime.Now
        };

        _tasks.Add(task);

        // 201 Created + a Location header pointing to GET /api/tasks/{id}
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, TaskDto.FromModel(task));
    }

    // PUT /api/tasks/5
    [HttpPut("{id}")]
    public ActionResult<TaskDto> Update(int id, UpdateTaskDto dto)
    {
        TaskItem? task = _tasks.GetById(id);
        if (task == null)
        {
            return NotFound();
        }

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim() ?? "";
        task.Priority = dto.Priority;
        task.IsDone = dto.IsDone;
        _tasks.Update(task);

        return Ok(TaskDto.FromModel(task));
    }

    // PATCH /api/tasks/5/status   (only marks the task as done / not done)
    [HttpPatch("{id}/status")]
    public ActionResult<TaskDto> UpdateStatus(int id, UpdateTaskStatusDto dto)
    {
        TaskItem? task = _tasks.GetById(id);
        if (task == null)
        {
            return NotFound();
        }

        task.IsDone = dto.IsDone!.Value;
        _tasks.Update(task);

        return Ok(TaskDto.FromModel(task));
    }

    // DELETE /api/tasks/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_tasks.GetById(id) == null)
        {
            return NotFound();
        }

        _tasks.Delete(id);
        return NoContent(); // 204
    }
}
