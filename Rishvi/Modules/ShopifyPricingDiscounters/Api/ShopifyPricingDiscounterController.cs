using Rishvi.Modules.ShopifyPricingDiscounters.Data.Permissions;
using Rishvi.Modules.ShopifyPricingDiscounters.Models.DTOs;
using Rishvi.Modules.ShopifyPricingDiscounters.Services;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.ShopifyPricingDiscounters.Api;

/// <summary>
/// Controller for managing Shopify pricing discounters.
/// </summary>
[Route("api/shopify-pricing-discounter")]
public class ShopifyPricingDiscounterController : BaseController
{
    private readonly IShopifyPricingDiscounterService _pricingDiscounterService;
    private readonly IWebHostEnvironment _environment;
    private readonly IRecurringCronJobsService _recurringCronJobsService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopifyPricingDiscounterController"/> class.
    /// </summary>
    /// <param name="pricingDiscounterService">The pricing discounter service.</param>
    /// <param name="environment">The web host environment.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    public ShopifyPricingDiscounterController(
        IShopifyPricingDiscounterService pricingDiscounterService,
        IWebHostEnvironment environment,
        IRecurringCronJobsService recurringCronJobsService)
    {
        _pricingDiscounterService = pricingDiscounterService;
        _environment = environment;
        _recurringCronJobsService = recurringCronJobsService;
    }

    /// <summary>
    /// Creates a new Shopify pricing discounter.
    /// </summary>
    /// <param name="dto">The Shopify pricing discounter create DTO.</param>
    /// <returns>The result of the create operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [ShopifyPricingDiscounterPermission.Create])]
    public async Task<IActionResult> Post([FromBody] ShopifyPricingDiscounterCreateDto dto)
    {
        return Result(await _pricingDiscounterService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing Shopify pricing discounter.
    /// </summary>
    /// <param name="dto">The Shopify pricing discounter edit DTO.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [ShopifyPricingDiscounterPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ShopifyPricingDiscounterEditDto dto)
    {
        return Result(await _pricingDiscounterService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets all Shopify pricing discounters.
    /// </summary>
    /// <returns>A list of all Shopify pricing discounters.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ShopifyPricingDiscounterPermission.List])]
    public async Task<IActionResult> Get()
    {
        return Result(await _pricingDiscounterService.GetAsync());
    }

    /// <summary>
    /// Stores the Shopify price discounter LinnWork and eBay file.
    /// </summary>
    /// <returns>The result of the store operation.</returns>
    [HttpGet, Route("store-linnWork-and-shopify-file")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> StoreShopifyPriceDiscounterLinnWorkAndEbayFile()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync("StoreShopifyPriceDiscounterLinnWorkAndShopifyFile", "Store Shopify Price Discounter LinnWork And Shopify File", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_pricingDiscounterService.StoreLinnWorkAndShopifFile());
        }
    }

    /// <summary>
    /// Gets the FTP Shopify files.
    /// </summary>
    /// <returns>A list of FTP Shopify files.</returns>
    [HttpGet("get-ftp-shopify-files")]
    [AuthorizeApiAdminUser(permissions: [ShopifyPricingDiscounterPermission.List])]
    public async Task<IActionResult> GetFTPFiles()
    {
        return Result(await _pricingDiscounterService.GetFTPFiles());
    }

    /// <summary>
    /// Downloads a Shopify file.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="fileType">The type of the file.</param>
    /// <returns>The file to download.</returns>
    [HttpGet("downloadShopifyFile/{fileName}/fileType/{fileType}")]
    [AuthorizeApiAdminUser(permissions: [ShopifyPricingDiscounterPermission.List])]
    public async Task<IActionResult> DownloadFile(string fileName, string fileType)
    {
        var result = await _pricingDiscounterService.DownloadFile(fileName, fileType);

        if (result.Success)
        {
            return File(result.Data, "application/octet-stream", fileName);
        }
        else
        {
            return BadRequest(result.Message);
        }
    }
}
