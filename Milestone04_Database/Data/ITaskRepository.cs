using Milestone04_Database.Models;

namespace Milestone04_Database.Data;

// An interface describes WHAT the data layer can do, not HOW.
// Milestone 03 used JSON files; here the same interface is implemented with SQL + Dapper.
public interface ITaskRepository
{
    List<TaskItem> GetByUser(int userId);
    TaskItem? GetById(int id);
    void Add(TaskItem task);
    void Update(TaskItem task);
    void Delete(int id);
}
