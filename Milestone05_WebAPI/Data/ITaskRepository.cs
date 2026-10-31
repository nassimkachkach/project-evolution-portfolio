using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

// Same interface as in Milestone 04, plus GetAll() for the API.
public interface ITaskRepository
{
    List<TaskItem> GetAll();
    List<TaskItem> GetByUser(int userId);
    TaskItem? GetById(int id);
    void Add(TaskItem task);
    void Update(TaskItem task);
    void Delete(int id);
}
