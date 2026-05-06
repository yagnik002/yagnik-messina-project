using Rishvi.Modules.PricingDiscounters.Data.Permissions;
using Rishvi.Modules.PricingDiscounters.Models.DTOs;
using Rishvi.Modules.PricingDiscounters.Services;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.PricingDiscounters.Api;

/// <summary>
/// Controller for managing pricing discounters.
/// </summary>
[Route("api/pricing-discounter")]
public class PricingDiscounterController : BaseController
{
    private readonly IPricingDiscounterService _pricingDiscounterService;
    private readonly IWebHostEnvironment _environment;
    private readonly IRecurringCronJobsService _recurringCronJobsService;

    /// <summary>
    /// Initializes a new instance of the <see cref="PricingDiscounterController"/> class.
    /// </summary>
    /// <param name="pricingDiscounterService">The pricing discounter service.</param>
    /// <param name="environment">The web host environment.</param>
    /// <param name="recurringCronJobsService">The recurring cron jobs service.</param>
    public PricingDiscounterController(
        IPricingDiscounterService pricingDiscounterService,
        IWebHostEnvironment environment,
        IRecurringCronJobsService recurringCronJobsService)
    {
        _pricingDiscounterService = pricingDiscounterService;
        _environment = environment;
        _recurringCronJobsService = recurringCronJobsService;
    }

    /// <summary>
    /// Creates a new pricing discounter.
    /// </summary>
    /// <param name="dto">The pricing discounter create DTO.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [PricingDiscounterPermission.Create])]
    public async Task<IActionResult> Post([FromBody] PricingDiscounterCreateDto dto)
    {
        return Result(await _pricingDiscounterService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing pricing discounter.
    /// </summary>
    /// <param name="dto">The pricing discounter edit DTO.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [PricingDiscounterPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] PricingDiscounterEditDto dto)
    {
        return Result(await _pricingDiscounterService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets all pricing discounters.
    /// </summary>
    /// <returns>A list of all pricing discounters.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [PricingDiscounterPermission.List])]
    public async Task<IActionResult> Get()
    {
        return Result(await _pricingDiscounterService.GetAsync());
    }

    /// <summary>
    /// Stores the price discounter LinnWork and eBay file.
    /// </summary>
    /// <returns>The result of the store operation.</returns>
    [HttpGet, Route("store-linnWork-and-ebay-file")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> StorePriceDiscounterLinnWorkAndEbayFile()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync("StorePriceDiscounterLinnWorkAndEbayFile", "Store Price Discounter LinnWork And Ebay File", HttpContext.Request.Headers));
        }
        else
        {
            return Result(_pricingDiscounterService.StoreLinnWorkAndEbayFile(null));
        }
    }

    /// <summary>
    /// Gets the FTP files.
    /// </summary>
    /// <returns>A list of FTP files.</returns>
    [HttpGet("get-ftp-files")]
    [AuthorizeApiAdminUser(permissions: [PricingDiscounterPermission.List])]
    public async Task<IActionResult> GetFTPFiles()
    {
        return Result(await _pricingDiscounterService.GetFTPFiles());
    }

    /// <summary>
    /// Downloads a file.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="fileType">The type of the file.</param>
    /// <returns>The file to download.</returns>
    [HttpGet("downloadFile/{fileName}/fileType/{fileType}")]
    [AuthorizeApiAdminUser(permissions: [PricingDiscounterPermission.List])]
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
