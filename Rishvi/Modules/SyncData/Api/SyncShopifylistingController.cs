using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for synchronizing Shopify listings.
/// </summary>
[ApiController]
[Route("api/shopify-listing")]
public class SyncShopifylistingController : BaseApiController
{
    private readonly ISyncShopifylistingService _syncShopifylistingService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncShopifylistingController"/> class.
    /// </summary>
    /// <param name="syncShopifylistingService">The Shopify listing synchronization service.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    /// <param name="environment">The web host environment.</param>
    public SyncShopifylistingController(
        ISyncShopifylistingService syncShopifylistingService, IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment)
    {
        _syncShopifylistingService = syncShopifylistingService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
    }

    /// <summary>
    /// Creates a new Shopify listing.
    /// </summary>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost("create-shopify-listing")]
    [ApiExplorerSettings(IgnoreApi = true)]
    // [AuthorizeApiAdminUser()]
    public async Task<IActionResult> CreateShopifylisting()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("ShopifyListing", "Shopify Listing", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_syncShopifylistingService.CreateShopifylisting());
        }
    }

    /// <summary>
    /// Gets the process type dropdown options.
    /// </summary>
    /// <returns>The process type dropdown options.</returns>
    [HttpGet("process-type-dropdown")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> GetProcessTypeDropdown()
    {
        return Result(await _syncShopifylistingService.GetProcessTypeDropdown());
    }

    /// <summary>
    /// Gets the listing type dropdown options.
    /// </summary>
    /// <returns>The listing type dropdown options.</returns>
    [HttpGet("listing-type-dropdown")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> GetListingTypeDropdown()
    {
        return Result(await _syncShopifylistingService.GetListingTypeDropdown());
    }

    /// <summary>
    /// Gets the count of Shopify and eBay listings processed today.
    /// </summary>
    /// <returns>The count of Shopify and eBay listings processed today.</returns>
    [HttpGet("today-processed-shopify-and-ebay-count")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> GetTodayProcessedShopifyAndEbayCount()
    {
        return Result(await _syncShopifylistingService.GetTodayProcessedShopifyAndEbayCount());
    }
}
