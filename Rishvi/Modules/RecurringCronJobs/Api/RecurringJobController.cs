using Rishvi.Modules.RecurringCronJobs.Models.DTOs;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.RecurringCronJobs.Api;

/// <summary>
/// Controller for managing recurring cron jobs.
/// </summary>
[Route("api/recurring-jobs")]
[ApiController]
public class RecurringCronJobController : BaseController
{
    private readonly IRecurringCronJobsService _recurringJobService;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringCronJobController"/> class.
    /// </summary>
    /// <param name="recurringJobService">The recurring job service.</param>
    /// <param name="databaseFormService">The database form service.</param>
    public RecurringCronJobController(
        IRecurringCronJobsService recurringJobService)
    {
        _recurringJobService = recurringJobService;
    }

    /// <summary>
    /// Gets a list of recurring cron jobs based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of recurring cron jobs.</returns>
    [HttpGet("")]
    public async Task<IActionResult> Get([FromQuery] RecurringCronJobFilterDto dto)
    {
        return Result(await _recurringJobService.ListAsync(dto));
    }

    /// <summary>
    /// Updates an existing recurring cron job.
    /// </summary>
    /// <param name="dto">The recurring cron job data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    public async Task<IActionResult> Put([FromBody] RecurringCronJobEditDto dto)
    {
        return Result(await _recurringJobService.UpdateCronJobAsync(dto));
    }
    
    /// <summary>
    /// Updates an existing recurring cron job.
    /// </summary>
    /// <param name="dto">The recurring cron job data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("run-now")]
    public async Task<IActionResult> RunNow([FromBody] RecurringCronJobRunNowDto dto)
    {
        return Result(await _recurringJobService.RunNowAsync(dto));
    }
}
