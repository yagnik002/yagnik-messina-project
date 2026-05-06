using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.Linnwork.Api;

/// <summary>
/// Controller for handling is SKU ready to list hangfire job operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FetchSkuReadyToListHangfireJobController(
    IRecurringCronJobsService recurringCronJobsService) : BaseApiController
{
    /// <summary>
    /// Creates the job if it does not exist and returns the result.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the fetch operations.</returns>
    [HttpPost("fetch-sku-ready-to-list")]
    public async Task<IActionResult> FetchSkuReadyToList()
    {
        return Result(
            await recurringCronJobsService
                .CreateIfNotExistsAsync(
                    HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE, 
                    HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_NAME, 
                    HttpContext.Request.Headers));

    }
    
    /// <summary>
    /// Runs the service.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the import operation.</returns>
    [HttpPost("run-now")]
    public IActionResult RunHangfireJobNow()
    {
        RecurringJob
            .TriggerJob(HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE);
        
        var response = new Result()
            .SetSuccess("Hangfire job triggered successfully.");
        
        return Result(response);
    }
}
