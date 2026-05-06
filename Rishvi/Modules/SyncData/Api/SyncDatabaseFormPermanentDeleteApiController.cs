using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for handling permanent deletion of archived database forms.
/// </summary>
[ApiController]
[Route("api/sync-archived-database-form")]
public class SyncDatabaseFormPermanentDeleteApiController : BaseApiController
{
    private readonly ISyncArchivedDatabaseFormService _syncArchivedDatabaseFormService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncDatabaseFormPermanentDeleteApiController"/> class.
    /// </summary>
    /// <param name="syncArchivedDatabaseFormService">The service for syncing archived database forms.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    /// <param name="environment">The web host environment.</param>
    public SyncDatabaseFormPermanentDeleteApiController(
        ISyncArchivedDatabaseFormService syncArchivedDatabaseFormService,
        IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment)
    {
        _syncArchivedDatabaseFormService = syncArchivedDatabaseFormService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
    }

    /// <summary>
    /// Permanently deletes archived database forms.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
    [HttpGet, Route("archived-database-form-permanent-delete")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ArchivedDatabaseFormPermanentDelete()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("ArchivedDatabaseFormPermanentDelete", "Archived DatabaseForm Permanent Delete", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_syncArchivedDatabaseFormService.ArchivedDatabaseFormPermanentDelete());
        }
    }
}
