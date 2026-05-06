using Rishvi.Modules.Dashboard.Models.DTOs;
using Rishvi.Modules.Dashboard.Services;
using Rishvi.Modules.DatabaseForms.Services;

namespace Rishvi.Modules.Dashboard.Api;

/// <summary>
/// Controller for managing dashboard-related operations.
/// </summary>
[Route("api/dashboard")]
public class DashbaordController : BaseController
{
    private readonly IDashboardService _dashbaordService;
    private readonly IDatabaseFormService _databaseFormService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashbaordController"/> class.
    /// </summary>
    /// <param name="dashbaordService">The dashboard service.</param>
    /// <param name="databaseFormService">The database form service.</param>
    public DashbaordController(
        IDashboardService dashbaordService, IDatabaseFormService databaseFormService)
    {
        _dashbaordService = dashbaordService;
        _databaseFormService = databaseFormService;
    }

    /// <summary>
    /// Exports database form by group list.
    /// </summary>
    /// <param name="obj">The dashboard count DTO.</param>
    /// <returns>The result of the export operation.</returns>
    [HttpPost, Route("dashboard-detail")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> ExportDatabaseFromByGrouplist([FromBody] DashboardCountDto obj)
    {
        return Result(await _dashbaordService.Get_DashboardDetail(obj, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets the dashboard chart detail.
    /// </summary>
    /// <param name="dto">The dashboard detail chart DTO.</param>
    /// <returns>The dashboard chart detail.</returns>
    [HttpGet, Route("dashboard-chart-detail")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> Get_DashboardChartDetail([FromQuery] DashboardDetailChartDto dto)
    {
        return Result(await _dashbaordService.Get_DashboardChartDetail(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets the TV screen data.
    /// </summary>
    /// <param name="dto">The TV screen DTO.</param>
    /// <returns>The TV screen data.</returns>
    [HttpGet("get-tv-screen")]
    //[AuthorizeApiAdminUser(permissions: new[] { DashboardPermission.StudioFormSubmissionChart, 
    //    DashboardPermission.ReviewCompletionChart, DashboardPermission.DatabaseFormSubmissionChart, 
    //    DashboardPermission.LinnworksOrderScreenChart  })]
    public async Task<IActionResult> GetTvScreen([FromQuery] TVScreenDto dto)
    {
        return Result(await _databaseFormService.TVScreen(dto));
    }

    /// <summary>
    /// Gets the dashboard reviewer accuracy.
    /// </summary>
    /// <param name="dto">The dashboard detail chart DTO.</param>
    /// <returns>The dashboard reviewer accuracy.</returns>
    [HttpGet, Route("dashboard-reviewer-accuracy")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> Get_DashboardReviewerAccuracy([FromQuery] DashboardDetailChartDto dto)
    {
        return Result(await _dashbaordService.GetReviewerAccuracy(dto, HttpContext.Request.Headers));
    }
}
