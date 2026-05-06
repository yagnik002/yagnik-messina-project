using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.Linnwork.Api;

/// <summary>
/// Controller for handling hello world hangfire job operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HelloWorldHangfireJobController(
    IRecurringCronJobsService recurringCronJobsService) : BaseApiController
{
    /// <summary>
    /// Creates the job if it does not exist and returns the result.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the fetch operations.</returns>
    [HttpPost("hello-world")]
    public async Task<IActionResult> HelloWorld()
    {
        return Result(
            await recurringCronJobsService
                .CreateIfNotExistsAsync(
                    HangfireJobConstants.HELLO_WORLD_JOB_CODE, 
                    HangfireJobConstants.HELLO_WORLD_JOB_NAME, 
                    HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Runs the hangfire job on demand.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the operation.</returns>
    [HttpPost("run-now")]
    public IActionResult RunHangfireJobNow()
    {
        RecurringJob
            .TriggerJob(HangfireJobConstants.HELLO_WORLD_JOB_CODE);
        
        var response = new Result()
            .SetSuccess("Hangfire job triggered successfully.");
        
        return Result(response);
    }
}
