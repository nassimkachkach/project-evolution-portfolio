using FinalProject.Dtos;
using FinalProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

/// <summary>The logged-in user's own tasks (CRUD).</summary>
/// <remarks>
/// The controller is thin: it receives the request, calls the service and returns the answer.
/// No SQL and no business rules here. Errors are thrown by the service and turned into
/// 400 / 403 / 404 by GlobalExceptionHandler.
/// </remarks>
[ApiController]
[Route("api/tasks")]
[Authorize]                          // every endpoint needs a valid token -> otherwise 401
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>Lists my tasks with search, filters, sorting and pagination.</summary>
    /// <remarks>Example: /api/tasks?search=project&amp;isDone=false&amp;sortBy=dueDate&amp;sortDirection=asc&amp;page=1&amp;pageSize=5</remarks>
    [HttpGet]
    [ProducesResponseType<PagedResult<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetMine([FromQuery] TaskQueryDto query)
    {
        return Ok(await _taskService.GetMyTasksAsync(query));
    }

    /// <summary>Returns one of my tasks.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TaskDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        return Ok(await _taskService.GetByIdAsync(id));
    }

    /// <summary>Creates a task for me.</summary>
    [HttpPost]
    [ProducesResponseType<TaskDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskDto>> Create(CreateTaskDto dto)
    {
        TaskDto task = await _taskService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);   // 201 + Location header
    }

    /// <summary>Replaces all editable fields of my task.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TaskDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> Update(int id, UpdateTaskDto dto)
    {
        return Ok(await _taskService.UpdateAsync(id, dto));
    }

    /// <summary>Marks my task as done or not done.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TaskDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> UpdateStatus(int id, UpdateTaskStatusDto dto)
    {
        return Ok(await _taskService.UpdateStatusAsync(id, dto));
    }

    /// <summary>Deletes my task.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _taskService.DeleteAsync(id);
        return NoContent();   // 204
    }
}
