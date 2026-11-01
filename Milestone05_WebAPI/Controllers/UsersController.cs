using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Data;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Services;

namespace Milestone05_WebAPI.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly ITaskRepository _tasks;

    public UsersController(IUserRepository users, ITaskRepository tasks)
    {
        _users = users;
        _tasks = tasks;
    }

    // GET /api/users
    [HttpGet]
    public ActionResult<List<UserDto>> GetAll()
    {
        return Ok(_users.GetAll().Select(UserDto.FromModel).ToList());
    }

    // GET /api/users/1
    [HttpGet("{id}")]
    public ActionResult<UserDto> GetById(int id)
    {
        User? user = _users.GetById(id);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(UserDto.FromModel(user));
    }

    // GET /api/users/1/tasks   -> uses the Users -> Tasks relationship
    [HttpGet("{id}/tasks")]
    public ActionResult<List<TaskDto>> GetTasksOfUser(int id)
    {
        if (_users.GetById(id) == null)
        {
            return NotFound();
        }

        return Ok(_tasks.GetByUser(id).Select(TaskDto.FromModel).ToList());
    }

    // POST /api/users   (register)
    [HttpPost]
    public ActionResult<UserDto> Create(CreateUserDto dto)
    {
        if (_users.GetByUsername(dto.Username) != null)
        {
            return Conflict(new { message = "This username is already taken." }); // 409
        }

        User user = new User
        {
            Username = dto.Username,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            CreatedAt = DateTime.Now
        };

        _users.Add(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, UserDto.FromModel(user));
    }
}
