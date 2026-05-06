using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.RecurringCronJobs.Services;


namespace Rishvi.Modules.Linnwork.Api;

/// <summary>
/// Controller to manage the recurring Start Image Enhancement job.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ImageEnhancementHangFireJobController(
    IRecurringCronJobsService recurringCronJobsService)
    : BaseApiController
{
    /// <summary>
    /// Creates (or updates) the recurring job entry.
    /// </summary>
    [HttpPost("create-job")]
    public async Task<IActionResult> CreateJob()
    {
        var result = await recurringCronJobsService.CreateIfNotExistsAsync(
            HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_CODE,
            HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_NAME,
            HttpContext.Request.Headers);

        return Result(result);
    }
    
    /// <summary>
    /// Runs the service.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the import operation.</returns>
    [HttpPost("run-now")]
    public IActionResult RunHangfireJobNow()
    {
        RecurringJob
            .TriggerJob(HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_CODE);
        
        var response = new Result()
            .SetSuccess("Hangfire job triggered successfully.");
        
        return Result(response);
    }
}



