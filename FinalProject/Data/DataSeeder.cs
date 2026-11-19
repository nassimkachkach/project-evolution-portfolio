using FinalProject.Entities;
using FinalProject.Services;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Data;

// Fills an EMPTY database with realistic sample data, so the API can be demonstrated
// right away. It runs at startup (see Program.cs) and does nothing if users already exist.
//
// Sample accounts (all with the password "Secret123" - test data for the local demo only):
//   admin  - role Admin, can open GET /api/reports/users
//   alice  - role User, 3 categories and 9 tasks
//   bob    - role User, 2 categories and 6 tasks
//
// Why not EF Core "HasData"? The password hashes use a random salt and the dates depend
// on "today", and HasData needs fixed values that never change between migrations.
public static class DataSeeder
{
    public const string SamplePassword = "Secret123";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        DateTime now = DateTime.UtcNow;

        User admin = NewUser("admin", Roles.Admin, now.AddDays(-30), passwordHasher);
        User alice = NewUser("alice", Roles.User, now.AddDays(-20), passwordHasher);
        User bob = NewUser("bob", Roles.User, now.AddDays(-15), passwordHasher);

        Category school = new Category { Name = "School", User = alice };
        Category home = new Category { Name = "Home", User = alice };
        Category work = new Category { Name = "Work", User = alice };
        Category sport = new Category { Name = "Sport", User = bob };
        Category shopping = new Category { Name = "Shopping", User = bob };

        List<TaskItem> tasks = new List<TaskItem>
        {
            // alice
            NewTask(alice, school, "Finish backend final project", "EF Core, JWT, Swagger and README", Priority.High, today.AddDays(5), now.AddDays(-10)),
            NewTask(alice, school, "Prepare defense presentation", "Show database, API and architecture", Priority.High, today.AddDays(6), now.AddDays(-4)),
            NewTask(alice, school, "Read chapter 7 about migrations", "", Priority.Medium, today.AddDays(-3), now.AddDays(-9)),   // overdue
            NewTask(alice, school, "Submit SQL homework", "Joins and GROUP BY", Priority.Medium, today.AddDays(-6), now.AddDays(-12), doneDaysAgo: 7),
            NewTask(alice, home, "Pay electricity bill", "", Priority.High, today.AddDays(-1), now.AddDays(-5)),                   // overdue
            NewTask(alice, home, "Clean the kitchen", "", Priority.Low, null, now.AddDays(-2), doneDaysAgo: 1),
            NewTask(alice, home, "Call grandmother", "Sunday afternoon", Priority.Medium, today.AddDays(3), now.AddDays(-1)),
            NewTask(alice, work, "Update CV", "Add the Task Tracker project", Priority.Low, today.AddDays(14), now.AddDays(-8)),
            NewTask(alice, null, "Buy a birthday present for Sam", "", Priority.Medium, today.AddDays(2), now.AddDays(-3)),

            // bob
            NewTask(bob, sport, "Run 5 km", "Before breakfast", Priority.Medium, today, now.AddDays(-2)),
            NewTask(bob, sport, "Renew gym membership", "", Priority.High, today.AddDays(-2), now.AddDays(-7)),                  // overdue
            NewTask(bob, sport, "Football training", "", Priority.Low, today.AddDays(-4), now.AddDays(-9), doneDaysAgo: 4),
            NewTask(bob, shopping, "Buy groceries", "Milk, bread, eggs, apples", Priority.Medium, today.AddDays(1), now.AddDays(-1)),
            NewTask(bob, shopping, "Order new headphones", "", Priority.Low, null, now.AddDays(-6), doneDaysAgo: 2),
            NewTask(bob, null, "Fix bike tyre", "", Priority.High, today.AddDays(4), now.AddDays(-3))
        };

        // Saved one by one, so the ids are always the same and the demo requests in
        // FinalProject.http can use them: users 1-3, categories 1-5 (alice 1-3, bob 4-5),
        // tasks 1-9 for alice and 10-15 for bob. (A batch insert does not keep the order.)
        foreach (User user in new[] { admin, alice, bob })
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        foreach (Category category in new[] { school, home, work, sport, shopping })
        {
            db.Categories.Add(category);
            await db.SaveChangesAsync();
        }

        foreach (TaskItem task in tasks)
        {
            db.Tasks.Add(task);
            await db.SaveChangesAsync();
        }
    }

    private static User NewUser(string username, string role, DateTime createdAt, IPasswordHasher passwordHasher)
    {
        return new User
        {
            Username = username,
            Role = role,
            PasswordHash = passwordHasher.Hash(SamplePassword),
            CreatedAt = createdAt
        };
    }

    private static TaskItem NewTask(User owner, Category? category, string title, string description,
        Priority priority, DateOnly? dueDate, DateTime createdAt, int? doneDaysAgo = null)
    {
        return new TaskItem
        {
            User = owner,
            Category = category,
            Title = title,
            Description = description,
            Priority = priority,
            DueDate = dueDate,
            CreatedAt = createdAt,
            IsDone = doneDaysAgo != null,
            CompletedAt = doneDaysAgo == null ? null : DateTime.UtcNow.AddDays(-doneDaysAgo.Value)
        };
    }
}
