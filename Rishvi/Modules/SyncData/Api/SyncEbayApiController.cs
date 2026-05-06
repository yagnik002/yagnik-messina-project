using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.SyncData.Data.Permissions;
using Rishvi.Modules.SyncData.Models.DTOs;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.SyncData.Api;

/// <summary>
/// Controller for synchronizing eBay data.
/// </summary>
[ApiController]
[Route("api/sync-ebay")]
public class SyncEbayApiController : BaseApiController
{
    private readonly ISyncEbayService _ebaySyncService;
    private readonly ISyncShopifylistingService _syncShopifylistingService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncEbayApiController"/> class.
    /// </summary>
    /// <param name="ebaySyncService">The eBay sync service.</param>
    /// <param name="syncShopifylistingService">The Shopify listing sync service.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    /// <param name="environment">The web host environment.</param>
    public SyncEbayApiController(
        ISyncEbayService ebaySyncService, ISyncShopifylistingService syncShopifylistingService, IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment)
    {
        _ebaySyncService = ebaySyncService;
        _syncShopifylistingService = syncShopifylistingService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
    }

    /// <summary>
    /// Ends and relists eBay listings.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("ebay-endListing-and-reListing")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> EbayEndListingAndReListing()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("EbayEndListingAndReListing", "Ebay EndListing and ReListing", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_ebaySyncService.EbayEndListingAndReListing());
        }
    }

    /// <summary>
    /// Synchronizes all eBay templates.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("sync-all-ebay-templates")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncAllEBayTemplates()
    {
        return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("SyncAllEBayTemplate", "Sync All Ebay Templates", HttpContext.Request.Headers));
    }

    /// <summary>
    /// Synchronizes eBay end and relist product.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("sync-ebay-end-relist-product")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncEbayEndAndReListingProduct()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("EbayEndAndReListingProduct", "Sync Ebay And ReListing Product", HttpContext.Request.Headers));
        }
        else
        {
            _ebaySyncService.EbayEndAndReListingProduct(null);
            return Result("OK");
        }
    }

    /// <summary>
    /// Synchronizes eBay templates.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("sync-ebay-templates")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncEBayTemplates()
    {
        return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("SyncEBayTemplates", "Sync Ebay Templates", HttpContext.Request.Headers));
    }

    /// <summary>
    /// Synchronizes all archived products.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("sync-all-archived-products")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncAllArchivedProducts()
    {
        return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("SyncAllArchivedProducts", "Sync All Archived Products", HttpContext.Request.Headers));
    }

    /// <summary>
    /// Synchronizes archived products.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("sync-archived-products")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncArchivedProducts()
    {
        return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("SyncArchivedProducts", "Sync Archived Products", HttpContext.Request.Headers));
    }

    /// <summary>
    /// Synchronizes the deletion of an eBay template.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("sync-delete-ebay-template")]
    //[AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> SyncDeleteEbayTemplate()
    {
        return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("SyncDeleteEbayTemplate", "Sync Delete Ebay Template", HttpContext.Request.Headers));
    }

    /// <summary>
    /// Creates an eBay listing.
    /// </summary>
    /// <returns>The result of the operation.</returns>
    [HttpPost("create-ebay-listing")]
    [ApiExplorerSettings(IgnoreApi = true)]
    // [AuthorizeApiAdminUser()]
    public async Task<IActionResult> CreateEbaylisting()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync("EbayListing", "Ebay Listing", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_syncShopifylistingService.CreateEbaylisting());
        }
    }

    /// <summary>
    /// Gets Shopify and eBay listings based on the provided filter.
    /// </summary>
    /// <param name="filterDto">The filter criteria.</param>
    /// <returns>A list of Shopify and eBay listings.</returns>
    [HttpGet("shopify-and-ebay-listing")]
    [AuthorizeApiAdminUser(permissions: [ListingDetailPermission.List])]
    public async Task<IActionResult> GetShopifyAndEbayListingAsync([FromQuery] ShopifyAndEbayListingFilterDto filterDto)
    {
        return Result(await _syncShopifylistingService.GetShopifyAndEbayListingAsync(filterDto));
    }

    /// <summary>
    /// Gets deleted eBay listings based on the provided filter.
    /// </summary>
    /// <param name="filterDto">The filter criteria.</param>
    /// <returns>A list of deleted eBay listings.</returns>
    [HttpGet("delete-ebay-listing")]
    [AuthorizeApiAdminUser(permissions: [DeletedEbayListingPermission.List])]
    public async Task<IActionResult> DeletedEbayListingAsync([FromQuery] DeleteTemplateRequestDto filterDto)
    {
        return Result(await _syncShopifylistingService.DeletedEbayListingAsync(filterDto));
    }

    /// <summary>
    /// Gets eBay end and relist data based on the provided filter.
    /// </summary>
    /// <param name="filterDto">The filter criteria.</param>
    /// <returns>A list of eBay end and relist data.</returns>
    [HttpGet("ebay-end-and-relist")]
    [AuthorizeApiAdminUser(permissions: [EbayEndAndRelistPermission.List])]
    public async Task<IActionResult> EbayEndAndRelistAsync([FromQuery] EbayEndAndRelistRequestDto filterDto)
    {
        return Result(await _syncShopifylistingService.EbayEndAndRelistAsync(filterDto));
    }
}
