using Dapper;
using Microsoft.Data.Sqlite;
using Milestone04_Database.Models;

namespace Milestone04_Database.Data;

// Read-only queries that use the relationship between Users and Tasks.
public class ReportRepository
{
    private readonly Database _database;

    public ReportRepository(Database database)
    {
        _database = database;
    }

    public List<UserTaskSummary> GetTaskSummaryPerUser()
    {
        // LEFT JOIN keeps users that have no tasks yet (they get 0).
        const string sql = """
            SELECT u.Username,
                   COUNT(t.Id)                     AS TotalTasks,
                   COALESCE(SUM(t.IsDone), 0)      AS DoneTasks
            FROM Users u
            LEFT JOIN Tasks t ON t.UserId = u.Id
            GROUP BY u.Id, u.Username
            ORDER BY TotalTasks DESC, u.Username;
            """;

        using SqliteConnection connection = _database.CreateConnection();
        return connection.Query<UserTaskSummary>(sql).ToList();
    }
}
