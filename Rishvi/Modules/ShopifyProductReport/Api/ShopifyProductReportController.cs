using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.ShopifyProductReport.Data.Permissions;
using Rishvi.Modules.ShopifyProductReport.Services;
using Rishvi.Modules.ShopifyProductReport.Models.DTOs;

namespace Rishvi.Modules.ShopifyProductReport.Api;

[Route("api/shopify-product-report")]
public class ShopifyProductReportController : BaseController
{
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IShopifyProductReportService _shopifyProductReportService;
    private readonly IWebHostEnvironment _environment;

    public ShopifyProductReportController(
        IRecurringCronJobsService recurringCronJobsService,
        IShopifyProductReportService shopifyProductReportService,
        IWebHostEnvironment environment)
    {
        _recurringCronJobsService = recurringCronJobsService;
        _shopifyProductReportService = shopifyProductReportService;
        _environment = environment;
    }

    /// <summary>
    /// Adds Shopify tagging process to the queue.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the operation.</returns>
    [HttpPost("add-shopify-tagging-process-in-queue")]
    public async Task<IActionResult> AddShopfifyTaggingProcessInQueue()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync(
                HangfireJobConstants.SHOPIFY_PRODUCT_TAGGING_JOB_CODE,
                HangfireJobConstants.SHOPIFY_PRODUCT_TAGGING_NAME,
                HttpContext.Request.Headers));
        }
        else
        {
            return Result(await _shopifyProductReportService.AddShopfifyTaggingProcessInQueue());
        }
    }

    /// <summary>
    /// Adds Shopify report process to the queue.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the operation.</returns>
    [HttpPost("add-shopify-report-process-in-queue")]
    public async Task<IActionResult> AddShopifyReportProcessInQueue()
    {
        if (_environment.IsProduction())
        {
            return Result(await _recurringCronJobsService.CreateIfNotExistsAsync(
                HangfireJobConstants.SHOPIFY_PRODUCT_REPORT_JOB_CODE,
                HangfireJobConstants.SHOPIFY_PRODUCT_REPORT_NAME,
                HttpContext.Request.Headers));
        }
        else
        {
            return Result(await _shopifyProductReportService.AddShopifyReportProcessInQueue());
        }
    }

    /// <summary>
    /// Adds Shopify tagging process to the queue (ad-hoc invocation).
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the operation.</returns>
    [HttpPost("add-shopify-tagging-process-adhoc")]
    public async Task<IActionResult> AddShopfifyTaggingProcessAdhoc()
    {
        return Result(await _shopifyProductReportService.AddShopfifyTaggingProcessInQueue());
    }

    /// <summary>
    /// Adds Shopify report process to the queue (ad-hoc invocation).
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> representing the result of the operation.</returns>
    [HttpPost("add-shopify-report-process-adhoc")]
    public async Task<IActionResult> AddShopifyReportProcessAdhoc()
    {
        return Result(await _shopifyProductReportService.AddShopifyReportProcessInQueue());
    }

    /// <summary>
    /// Gets a list of Shopify process data based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of Shopify process data.</returns>
    [HttpGet("shopify-process-data")]
    [AuthorizeApiAdminUser(permissions: [ShopifyProductReportPermission.ShopifyProcessDataList])]
    public async Task<IActionResult> GetShopifyProcessData([FromQuery] ShopifyProcessDataFilterDto dto)
    {
        return Result(await _shopifyProductReportService.ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a list of Shopify process queue based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of Shopify process queue.</returns>
    [HttpGet("shopify-process-queue")]
    [AuthorizeApiAdminUser(permissions: [ShopifyProductReportPermission.ShopifyProcessQueueList])]
    public async Task<IActionResult> GetShopifyProcessQueue([FromQuery] ShopifyProcessQueueFilterDto dto)
    {
        return Result(await _shopifyProductReportService.ListQueueAsync(dto, HttpContext.Request.Headers));
    }
}
