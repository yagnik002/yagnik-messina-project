using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.Linnwork.Api;

/// <summary>
/// Controller for handling fetching SKU BinRack hangfire job operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FetchSkuBinRackHangfireJobController(
    IRecurringCronJobsService recurringCronJobsService)
    : BaseApiController
{
    /// <summary>
    /// Creates the job if it does not exist and returns the result.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the fetch operations.</returns>
    [HttpPost("fetch-sku-binracks")]
    public async Task<IActionResult> ImportScheduledSkus()
    {
        return Result(
            await recurringCronJobsService
                .CreateIfNotExistsAsync(
                    HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE, 
                    HangfireJobConstants.FETCH_SKU_BINRACK_JOB_NAME, 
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
            .TriggerJob(HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE);
        
        var response = new Result()
            .SetSuccess("Hangfire job triggered successfully.");
        
        return Result(response);
    }
}
