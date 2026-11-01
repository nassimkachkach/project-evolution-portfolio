using Dapper;
using Microsoft.Data.Sqlite;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

// Same interface as the JSON version in Milestone 03, but the data is stored in SQL tables.
// Dapper runs the SQL and turns each result row into a User object.
public class DapperUserRepository : IUserRepository
{
    private readonly Database _database;

    public DapperUserRepository(Database database)
    {
        _database = database;
    }

    public List<User> GetAll()
    {
        using SqliteConnection connection = _database.CreateConnection();
        return connection.Query<User>("SELECT Id, Username, PasswordHash, CreatedAt FROM Users ORDER BY Id").ToList();
    }

    public User? GetById(int id)
    {
        using SqliteConnection connection = _database.CreateConnection();
        return connection.QuerySingleOrDefault<User>(
            "SELECT Id, Username, PasswordHash, CreatedAt FROM Users WHERE Id = @Id",
            new { Id = id });
    }

    public User? GetByUsername(string username)
    {
        using SqliteConnection connection = _database.CreateConnection();
        return connection.QuerySingleOrDefault<User>(
            "SELECT Id, Username, PasswordHash, CreatedAt FROM Users WHERE Username = @Username",
            new { Username = username });
    }

    public void Add(User user)
    {
        const string sql = """
            INSERT INTO Users (Username, PasswordHash, CreatedAt)
            VALUES (@Username, @PasswordHash, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        using SqliteConnection connection = _database.CreateConnection();
        user.Id = connection.ExecuteScalar<int>(sql, user);
    }
}
