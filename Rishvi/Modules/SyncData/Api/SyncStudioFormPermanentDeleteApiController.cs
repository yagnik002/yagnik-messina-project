using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for handling the permanent deletion of archived studio forms.
/// </summary>
[ApiController]
[Route("api/sync-archived-studio-form")]
public class SyncStudioFormPermanentDeleteApiController : BaseApiController
{
    private readonly ISyncArchivedStudioFormService _syncArchivedStudioFormService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncStudioFormPermanentDeleteApiController"/> class.
    /// </summary>
    /// <param name="syncArchivedStudioFormService">The service for syncing archived studio forms.</param>
    /// <param name="recurringCronJobsService">The service for managing recurring cron jobs.</param>
    /// <param name="environment">The web hosting environment.</param>
    public SyncStudioFormPermanentDeleteApiController(
        ISyncArchivedStudioFormService syncArchivedStudioFormService,
        IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment)
    {
        _syncArchivedStudioFormService = syncArchivedStudioFormService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
    }

    /// <summary>
    /// Permanently deletes archived studio forms.
    /// </summary>
    /// <returns>The result of the deletion operation.</returns>
    [HttpGet, Route("archived-studio-form-permanent-delete")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ArchivedStudioFormPermanentDelete()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("ArchivedStudioFormPermanentDelete", "Archived StudioForm Permanent Delete", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_syncArchivedStudioFormService.ArchivedStudioFormPermanentDelete());
        }
    }
}
