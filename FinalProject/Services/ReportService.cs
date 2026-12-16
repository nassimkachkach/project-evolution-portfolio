using FinalProject.Dtos;
using FinalProject.Repositories;

namespace FinalProject.Services;

public interface IReportService
{
    Task<MySummaryDto> GetMySummaryAsync();
    Task<List<UserOverviewDto>> GetUsersOverviewAsync();
}

public class ReportService : IReportService
{
    private readonly IReportRepository _reports;
    private readonly ICurrentUserService _currentUser;

    public ReportService(IReportRepository reports, ICurrentUserService currentUser)
    {
        _reports = reports;
        _currentUser = currentUser;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public async Task<MySummaryDto> GetMySummaryAsync()
    {
        MySummaryDto summary = await _reports.GetSummaryForUserAsync(_currentUser.UserId, Today);

        // Calculations that are not database work belong in the service.
        summary.OpenTasks = summary.TotalTasks - summary.DoneTasks;
        summary.CompletionPercent = summary.TotalTasks == 0
            ? 0
            : Math.Round(summary.DoneTasks * 100.0 / summary.TotalTasks, 1);

        return summary;
    }

    // Only for admins - the controller checks the role with [Authorize(Roles = "Admin")].
    public Task<List<UserOverviewDto>> GetUsersOverviewAsync()
    {
        return _reports.GetUsersOverviewAsync(Today);
    }
}
