using Milestone04_Database.Data;
using Milestone04_Database.Models;

// Milestone 04 - Database Application (Day 7)
// Today: create the SQLite database and test the Dapper repositories.
// The services and console menus from Milestone 03 are connected next.

Database database = new Database("Data Source=tasktracker.db;Foreign Keys=True");
database.Initialize(Path.Combine(AppContext.BaseDirectory, "Sql", "schema.sql"));

IUserRepository users = new DapperUserRepository(database);
ITaskRepository tasks = new DapperTaskRepository(database);

User? demo = users.GetByUsername("demo");
if (demo == null)
{
    demo = new User { Username = "demo", PasswordHash = "not-a-real-hash", CreatedAt = DateTime.Now };
    users.Add(demo);
}

tasks.Add(new TaskItem
{
    UserId = demo.Id,
    Title = "Test task from Dapper",
    Priority = Priority.Medium,
    CreatedAt = DateTime.Now
});

Console.WriteLine($"Tasks of '{demo.Username}' in the database:");
foreach (TaskItem task in tasks.GetByUser(demo.Id))
{
    Console.WriteLine(task);
}
