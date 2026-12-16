using FinalProject.Entities;

namespace FinalProject.Dtos;

// GET /api/reports/my-summary - statistics about the logged-in user's tasks.
public class MySummaryDto
{
    public int TotalTasks { get; set; }
    public int DoneTasks { get; set; }
    public int OpenTasks { get; set; }
    public int OverdueTasks { get; set; }
    public double CompletionPercent { get; set; }
    public List<CategoryStatDto> ByCategory { get; set; } = new();
    public List<PriorityStatDto> ByPriority { get; set; } = new();
}

public class CategoryStatDto
{
    public string CategoryName { get; set; } = "";
    public int TotalTasks { get; set; }
    public int DoneTasks { get; set; }
}

public class PriorityStatDto
{
    public Priority Priority { get; set; }
    public int TotalTasks { get; set; }
    public int OpenTasks { get; set; }
}

// GET /api/reports/users (Admin only) - one row per user.
// The same idea as the "Statistics" report of Milestone 04 (LEFT JOIN + GROUP BY).
public class UserOverviewDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "";
    public int CategoryCount { get; set; }
    public int TotalTasks { get; set; }
    public int DoneTasks { get; set; }
    public int OverdueTasks { get; set; }
}
