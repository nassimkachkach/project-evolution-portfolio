using FinalProject.Data;
using FinalProject.Dtos;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Repositories;

// Read-only queries with JOIN + GROUP BY + COUNT/SUM (aggregation).
// The SQL that EF Core generates is shown in the console (Development logging),
// and the same queries written by hand are in Sql/queries.sql.
public interface IReportRepository
{
    Task<MySummaryDto> GetSummaryForUserAsync(int userId, DateOnly today);
    Task<List<UserOverviewDto>> GetUsersOverviewAsync(DateOnly today);
}

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _db;

    public ReportRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MySummaryDto> GetSummaryForUserAsync(int userId, DateOnly today)
    {
        IQueryable<TaskItem> myTasks = _db.Tasks.Where(t => t.UserId == userId);

        MySummaryDto summary = new MySummaryDto
        {
            TotalTasks = await myTasks.CountAsync(),
            DoneTasks = await myTasks.CountAsync(t => t.IsDone),
            OverdueTasks = await myTasks.CountAsync(t => !t.IsDone && t.DueDate != null && t.DueDate < today)
        };

        // SELECT c.Name, COUNT(*), SUM(CASE WHEN t.IsDone = 1 THEN 1 ELSE 0 END)
        // FROM Tasks t LEFT JOIN Categories c ON c.Id = t.CategoryId
        // WHERE t.UserId = @userId GROUP BY c.Name
        var byCategory = await myTasks
            .GroupBy(t => t.Category!.Name)
            .Select(g => new
            {
                Name = g.Key,
                Total = g.Count(),
                Done = g.Sum(t => t.IsDone ? 1 : 0)
            })
            .ToListAsync();

        summary.ByCategory = byCategory
            .Select(row => new CategoryStatDto
            {
                CategoryName = row.Name ?? "(no category)",
                TotalTasks = row.Total,
                DoneTasks = row.Done
            })
            .OrderByDescending(row => row.TotalTasks)
            .ToList();

        // SELECT Priority, COUNT(*), SUM(...) FROM Tasks WHERE UserId = @userId GROUP BY Priority
        summary.ByPriority = await myTasks
            .GroupBy(t => t.Priority)
            .Select(g => new PriorityStatDto
            {
                Priority = g.Key,
                TotalTasks = g.Count(),
                OpenTasks = g.Sum(t => t.IsDone ? 0 : 1)
            })
            .OrderByDescending(row => row.Priority)
            .ToListAsync();

        return summary;
    }

    public Task<List<UserOverviewDto>> GetUsersOverviewAsync(DateOnly today)
    {
        // One row per user, with sub-queries that count the related rows.
        // Users without tasks are included (like a LEFT JOIN) and get 0.
        return _db.Users
            .OrderBy(u => u.Username)
            .Select(u => new UserOverviewDto
            {
                UserId = u.Id,
                Username = u.Username,
                Role = u.Role,
                CategoryCount = u.Categories.Count(),
                TotalTasks = u.Tasks.Count(),
                DoneTasks = u.Tasks.Count(t => t.IsDone),
                OverdueTasks = u.Tasks.Count(t => !t.IsDone && t.DueDate != null && t.DueDate < today)
            })
            .ToListAsync();
    }
}
