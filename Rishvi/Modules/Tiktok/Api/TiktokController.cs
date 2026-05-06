using Rishvi.Modules.Tiktok.Data.Permissions;
using Rishvi.Modules.Tiktok.Models.DTOs;
using Rishvi.Modules.Tiktok.Services;

namespace Rishvi.Modules.Tiktok.Api;

/// <summary>
/// Controller for managing TikTok related operations.
/// </summary>
[Route("api/Tiktok")]
public class TiktokController : BaseController
{
    private readonly ITiktokAdminService _tiktokAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TiktokController"/> class.
    /// </summary>
    /// <param name="tiktokAdminService">The TikTok admin service.</param>
    public TiktokController(
        ITiktokAdminService tiktokAdminService)
    {
        _tiktokAdminService = tiktokAdminService;
    }

    /// <summary>
    /// Gets a list of TikTok items based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of TikTok items.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [TiktokPermission.List])]
    public async Task<IActionResult> Get([FromQuery] TiktokFilterDto dto)
    {
        return Result(await _tiktokAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a TikTok item by its ID.
    /// </summary>
    /// <param name="id">The ID of the TikTok item.</param>
    /// <returns>The TikTok item with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [TiktokPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _tiktokAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Gets all TikTok key-value pairs.
    /// </summary>
    /// <returns>A list of all TikTok key-value pairs.</returns>
    [HttpGet("get-all-Tiktok")]
    public async Task<IActionResult> GetTiktokKeyValue()
    {
        return Result(await _tiktokAdminService.GetTiktokKeyValue(HttpContext.Request.Headers));
    }

    /// <summary>
    /// Creates a new TikTok item.
    /// </summary>
    /// <param name="dto">The TikTok creation data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [TiktokPermission.Create])]
    public async Task<IActionResult> Post([FromBody] TiktokCreateDto dto)
    {
        return Result(await _tiktokAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing TikTok item.
    /// </summary>
    /// <param name="dto">The TikTok edit data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [TiktokPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] TiktokEditDto dto)
    {
        return Result(await _tiktokAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes TikTok items based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the TikTok items to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [TiktokPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _tiktokAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edit Delete TikTok
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deleteId"></param>
    /// <returns></returns>
    [HttpPost, Route("edit-delete-tiktok")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> EditDelete(Guid id, Guid deleteId)
    {
        return Result(await _tiktokAdminService.EditDeleteAsync(id, deleteId));
    }
}
