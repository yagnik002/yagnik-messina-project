using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for managing sync import configurations.
/// </summary>
[ApiController]
[Route("api/sync-import-configuration")]
public class SyncImportConfigurationApiController : BaseApiController
{
    private readonly IImportConfigurationService _importConfigurationService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncImportConfigurationApiController"/> class.
    /// </summary>
    /// <param name="importConfigurationService">The import configuration service.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    /// <param name="environment">The web host environment.</param>
    public SyncImportConfigurationApiController(
        IImportConfigurationService importConfigurationService,
        IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment)
    {
        _importConfigurationService = importConfigurationService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
    }

    /// <summary>
    /// Gets the import configuration cron.
    /// </summary>
    /// <returns>The import configuration cron.</returns>
    [HttpPost("get-import-configuration-cron")]
    [ApiExplorerSettings(IgnoreApi = true)]
    // [AuthorizeApiAdminUser()]
    public async Task<IActionResult> GetImportConfiguration()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("GetImportConfiguration", "Get Import Configuration", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_importConfigurationService.GetImportConfiguration());
        }
    }
}
