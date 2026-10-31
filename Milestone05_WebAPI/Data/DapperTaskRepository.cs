using Dapper;
using Microsoft.Data.Sqlite;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public class DapperTaskRepository : ITaskRepository
{
    private const string SelectColumns =
        "SELECT Id, UserId, Title, Description, Priority, IsDone, CreatedAt FROM Tasks";

    private readonly Database _database;

    public DapperTaskRepository(Database database)
    {
        _database = database;
    }

    public List<TaskItem> GetAll()
    {
        using SqliteConnection connection = _database.CreateConnection();
        return connection.Query<TaskItem>($"{SelectColumns} ORDER BY Id").ToList();
    }

    public List<TaskItem> GetByUser(int userId)
    {
        using SqliteConnection connection = _database.CreateConnection();
        return connection.Query<TaskItem>(
            $"{SelectColumns} WHERE UserId = @UserId ORDER BY IsDone, Priority DESC",
            new { UserId = userId }).ToList();
    }

    public TaskItem? GetById(int id)
    {
        using SqliteConnection connection = _database.CreateConnection();
        return connection.QuerySingleOrDefault<TaskItem>(
            $"{SelectColumns} WHERE Id = @Id",
            new { Id = id });
    }

    public void Add(TaskItem task)
    {
        const string sql = """
            INSERT INTO Tasks (UserId, Title, Description, Priority, IsDone, CreatedAt)
            VALUES (@UserId, @Title, @Description, @Priority, @IsDone, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        using SqliteConnection connection = _database.CreateConnection();
        task.Id = connection.ExecuteScalar<int>(sql, task);
    }

    public void Update(TaskItem task)
    {
        const string sql = """
            UPDATE Tasks
            SET Title = @Title, Description = @Description, Priority = @Priority, IsDone = @IsDone
            WHERE Id = @Id;
            """;

        using SqliteConnection connection = _database.CreateConnection();
        connection.Execute(sql, task);
    }

    public void Delete(int id)
    {
        using SqliteConnection connection = _database.CreateConnection();
        connection.Execute("DELETE FROM Tasks WHERE Id = @Id", new { Id = id });
    }
}
