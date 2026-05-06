using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for synchronizing data.
/// </summary>
[ApiController]
[Route("api/sync-data")]
public class SyncDataApiController : BaseApiController
{
    private readonly IPriceSoldSyncService _priceSoldSyncService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncDataApiController"/> class.
    /// </summary>
    /// <param name="priceSoldSyncService">The price sold sync service.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    /// <param name="environment">The web host environment.</param>
    public SyncDataApiController(
        IPriceSoldSyncService priceSoldSyncService,
        IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment)
    {
        _priceSoldSyncService = priceSoldSyncService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
    }

    /// <summary>
    /// Synchronizes the price sold data.
    /// </summary>
    /// <returns>The result of the synchronization operation.</returns>
    [HttpGet("sync-price-sold")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> SyncPriceSold()
    {
        return Result(await _priceSoldSyncService.SyncPriceSold());
    }

    /// <summary>
    /// Synchronizes the price retail data.
    /// </summary>
    /// <returns>The result of the synchronization operation.</returns>
    [HttpGet("sync-price-retail")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> SyncPriceRetail()
    {
        return Result(await _priceSoldSyncService.SyncPriceRetail());
    }

    /// <summary>
    /// Schedules the price sold synchronization.
    /// </summary>
    /// <returns>The result of the scheduling operation.</returns>
    [HttpGet, Route("schedule-price-sold")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SchedulePriceSold()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("LinnworksPriceSoldSync", "Linnworks Price Sold", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_priceSoldSyncService.SyncPriceSold());
        }
    }

    /// <summary>
    /// Schedules the price retail synchronization.
    /// </summary>
    /// <returns>The result of the scheduling operation.</returns>
    [HttpGet, Route("schedule-price-retail")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SchedulePriceRetail()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("LinnworksPriceRetailSync", "Linnworks Price Retail", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_priceSoldSyncService.SyncPriceRetail());
        }
    }
}
