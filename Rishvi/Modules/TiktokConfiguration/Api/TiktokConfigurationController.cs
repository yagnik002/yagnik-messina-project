using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.TiktokConfiguration.Data.Permissions;
using Rishvi.Modules.TiktokConfiguration.Models.DTOs;
using Rishvi.Modules.TiktokConfiguration.Services;

namespace Rishvi.Modules.TiktokConfiguration.Api;

/// <summary>
/// Controller for managing TikTok configurations.
/// </summary>
[Route("api/tiktok-configuration")]
public class TiktokConfigurationController : BaseController
{
    private readonly ITiktokConfigurationService _tiktokConfigurationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TiktokConfigurationController"/> class.
    /// </summary>
    /// <param name="tiktokConfigurationService">The TikTok configuration service.</param>
    public TiktokConfigurationController(ITiktokConfigurationService tiktokConfigurationService)
    {
        _tiktokConfigurationService = tiktokConfigurationService;
    }

    /// <summary>
    /// Creates a new TikTok mapping.
    /// </summary>
    /// <param name="mapList">The list of mappings to create.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("create-tiktok-mapping")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> CreateMapping([FromBody] List<string> mapList)
    {
        return Result(await _tiktokConfigurationService.CreateTiktokEbayCategoryMappingAsync(mapList, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets all TikTok mappings.
    /// </summary>
    /// <returns>A list of all TikTok mappings.</returns>
    [HttpGet, Route("get-all-tiktok-mapping")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> GetAllTiktokMapping()
    {
        return Result(await _tiktokConfigurationService.GetTiktokMappingAsync());
    }

    /// <summary>
    /// Creates a new TikTok configuration.
    /// </summary>
    /// <param name="dto">The TikTok configuration data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [TiktokConfigurationPermission.Create])]
    public async Task<IActionResult> Post([FromBody] TiktokConfigurationCreateDto dto)
    {
        return Result(await _tiktokConfigurationService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing TikTok configuration.
    /// </summary>
    /// <param name="dto">The TikTok configuration data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [TiktokConfigurationPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] TiktokConfigurationEditDto dto)
    {
        return Result(await _tiktokConfigurationService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a TikTok configuration.
    /// </summary>
    /// <returns>The TikTok configuration.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [TiktokConfigurationPermission.List])]
    public async Task<IActionResult> Get()
    {
        return Result(await _tiktokConfigurationService.GetAsync());
    }

    /// <summary>
    /// Gets all TikTok configurations.
    /// </summary>
    /// <returns>A list of all TikTok configurations.</returns>
    [HttpGet("get-all-tiktok")]
    [AuthorizeApiAdminUser]
    public async Task<IActionResult> GetAllTiktokAsync()
    {
        return Result(await _tiktokConfigurationService.GetAllTiktok());
    }

    /// <summary>
    /// Gets all eBay categories.
    /// </summary>
    /// <returns>A list of all eBay categories.</returns>
    [HttpGet("get-all-ebay-category")]
    [AuthorizeApiAdminUser]
    public async Task<IActionResult> GetAllEbayCategoryAsync()
    {
        return Result(await _tiktokConfigurationService.GetAllEbayCategoryAsync());
    }
}


