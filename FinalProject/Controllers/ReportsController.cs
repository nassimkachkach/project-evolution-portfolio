using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

/// <summary>Statistics (aggregation queries).</summary>
[ApiController]
[Route("api/reports")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Statistics about my tasks: totals, overdue, per category and per priority.</summary>
    [HttpGet("my-summary")]
    [ProducesResponseType<MySummaryDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<MySummaryDto>> MySummary()
    {
        return Ok(await _reportService.GetMySummaryAsync());
    }

    /// <summary>All users with their task counts. Only for the Admin role.</summary>
    /// <remarks>A normal user gets 403 Forbidden.</remarks>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("users")]
    [ProducesResponseType<List<UserOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserOverviewDto>>> UsersOverview()
    {
        return Ok(await _reportService.GetUsersOverviewAsync());
    }
}
