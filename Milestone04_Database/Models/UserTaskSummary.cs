namespace Milestone04_Database.Models;

// One row of the statistics report (result of a JOIN + GROUP BY query).
public class UserTaskSummary
{
    public string Username { get; set; } = "";
    public int TotalTasks { get; set; }
    public int DoneTasks { get; set; }
}
