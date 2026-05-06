using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.Linnwork.Services;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.Linnwork.Api;

/// <summary>
/// Controller for handling SKU import hangfire job operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SkuImportHangfireJobController(
    IRecurringCronJobsService recurringCronJobsService) : BaseApiController
{
    /// <summary>
    /// Creates the job if it does not exist and returns the result for importing scheduled SKUs.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the import operation.</returns>
    [HttpPost("import-scheduled-skus")]
    public async Task<IActionResult> ImportScheduledSkus()
    {
        return Result(
            await recurringCronJobsService
                .CreateIfNotExistsAsync(
                    HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE, 
                    HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_NAME, 
                    HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Runs the service.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the import operation.</returns>
    [HttpPost("run-now")]
    public IActionResult RunHangfireJobNow()
    {
        RecurringJob.TriggerJob(HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE);
        
        var response = new Result()
            .SetSuccess("Hangfire job triggered successfully.");
        
        return Result(response);
    }
}
