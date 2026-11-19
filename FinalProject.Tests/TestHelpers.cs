using FinalProject.Data;
using FinalProject.Entities;
using FinalProject.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Tests;

// A fresh in-memory SQLite database for every test.
// The same AppDbContext and repositories as the real API are used, only the database engine differs.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();    // the in-memory database lives as long as the connection is open

        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new AppDbContext(options);
        Db.Database.EnsureCreated();
    }

    public AppDbContext Db { get; }

    public User AddUser(string username)
    {
        User user = new User { Username = username, PasswordHash = "x", Role = Roles.User, CreatedAt = DateTime.UtcNow };
        Db.Users.Add(user);
        Db.SaveChanges();
        return user;
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}

// Instead of a real HTTP request with a token, the test decides who the "logged-in" user is.
// This is possible because the services depend on the ICurrentUserService interface (DI).
public class FakeCurrentUser : ICurrentUserService
{
    public FakeCurrentUser(int userId)
    {
        UserId = userId;
    }

    public int UserId { get; set; }
    public string Username => "test";
    public bool IsAdmin => false;
}
