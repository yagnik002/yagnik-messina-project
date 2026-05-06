using Rishvi.Modules.EbayScrapeSettings.Data.Permissions;
using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;
using Rishvi.Modules.EbayScrapeSettings.Services;

namespace Rishvi.Modules.EbayScrapeSettings.Api;

/// <summary>
/// Controller for managing eBay scrape settings.
/// </summary>
[Route("api/ebay-scrape-setting")]
public class EbayScrapeSettingController : BaseController
{
    private readonly IEbayScrapeSettingAdminService _ebayScrapeSettingAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbayScrapeSettingController"/> class.
    /// </summary>
    /// <param name="ebayScrapeSettingAdminService">The eBay scrape setting admin service.</param>
    public EbayScrapeSettingController(
        IEbayScrapeSettingAdminService ebayScrapeSettingAdminService)
    {
        _ebayScrapeSettingAdminService = ebayScrapeSettingAdminService;
    }

    /// <summary>
    /// Gets a list of eBay scrape settings based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of eBay scrape settings.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.List])]
    public async Task<IActionResult> Get([FromQuery] EbayScrapeSettingFilterDto dto)
    {
        return Result(await _ebayScrapeSettingAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets an eBay scrape setting by its ID.
    /// </summary>
    /// <param name="id">The ID of the eBay scrape setting.</param>
    /// <returns>The eBay scrape setting with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _ebayScrapeSettingAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates the system ID for existing records.
    /// </summary>
    /// <returns>The result of the update operation.</returns>
    [HttpGet("UpdateSystemId")]
    public async Task<IActionResult> UpdateSystemId()
    {
        return Result(await _ebayScrapeSettingAdminService.UpdateExistingRecordSystemId());
    }

    /// <summary>
    /// Gets an overview of the eBay scrape.
    /// </summary>
    /// <returns>The eBay scrape overview.</returns>
    [HttpGet("ScrapeOverview")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.EbayScrapeOverview])]
    public async Task<IActionResult> ScrapeOverview()
    {
        return Result(await _ebayScrapeSettingAdminService.ScrapeOverview());
    }

    /// <summary>
    /// Gets a list of eBay scrape data based on the provided filter.
    /// </summary>
    /// <param name="ebayScrapeListFilterDto">The filter criteria.</param>
    /// <returns>A filtered list of eBay scrape data.</returns>
    [HttpGet("EbayScrapeDataList")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.EbayList])]
    public async Task<IActionResult> EbayScrapeDataList([FromQuery] EbayScrapeListFilterDto ebayScrapeListFilterDto)
    {
        return Result(await _ebayScrapeSettingAdminService.EbayScrapeDataList(ebayScrapeListFilterDto));
    }

    /// <summary>
    /// Creates a new eBay scrape setting.
    /// </summary>
    /// <param name="dto">The eBay scrape setting data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.Create])]
    public async Task<IActionResult> Post([FromBody] EbayScrapeSettingCreateDto dto)
    {
        return Result(await _ebayScrapeSettingAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing eBay scrape setting.
    /// </summary>
    /// <param name="dto">The eBay scrape setting data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] EbayScrapeSettingEditDto dto)
    {
        return Result(await _ebayScrapeSettingAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes eBay scrape settings based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the eBay scrape settings to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [EbayScrapeSettingPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _ebayScrapeSettingAdminService.DeleteAsync(dto));
    }

    
}
