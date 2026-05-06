using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for synchronizing channel data.
/// </summary>
[ApiController]
[Route("api/sync-channel")]
public class SyncChannelApiController : BaseApiController
{
    private readonly ISyncChannelService _syncChannelService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;
    private readonly ISyncExtendedPropertiesService _syncExtendedPropertiesService;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncChannelApiController"/> class.
    /// </summary>
    /// <param name="syncChannelService">The sync channel service.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    /// <param name="environment">The web host environment.</param>
    /// <param name="syncExtendedPropertiesService">The sync extended properties service.</param>
    public SyncChannelApiController(
        ISyncChannelService syncChannelService,
        IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment,
        ISyncExtendedPropertiesService syncExtendedPropertiesService)
    {
        _syncChannelService = syncChannelService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
        _syncExtendedPropertiesService = syncExtendedPropertiesService;
    }

    /// <summary>
    /// Schedules the sync channel download listing.
    /// </summary>
    /// <returns>The result of the scheduling operation.</returns>
    [HttpGet, Route("schedule-sync-channel-download-list")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ScheduleSyncChannelDownloadListing()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("ChannelDownloadListing", "Channel Download Listing", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_syncChannelService.SyncChannelDownloadListing());
        }
    }

    /// <summary>
    /// Schedules the sync channel linked SKU.
    /// </summary>
    /// <returns>The result of the scheduling operation.</returns>
    [HttpGet, Route("schedule-sync-channel-linked-sku")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ScheduleSyncChannelLinkedSKU()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("ChannelLinkedSKU", "Channel Linked SKU", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_syncChannelService.SyncChannelLinkedSKU());
        }
    }

    /// <summary>
    /// Synchronizes the extended properties.
    /// </summary>
    /// <returns>The result of the synchronization operation.</returns>
    [HttpGet, Route("sync-extended-properties")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncExtendedProperties()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("SyncExtendedProperty", "Sync Extended Property", HttpContext.Request.Headers));
        }
        else
        {
            return Result(await _syncExtendedPropertiesService.SyncData(null));
        }
    }
}
