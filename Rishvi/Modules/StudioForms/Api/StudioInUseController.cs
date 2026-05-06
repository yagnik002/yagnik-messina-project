using Rishvi.Modules.StudioForms.Data.Permissions;
using Rishvi.Modules.StudioForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Services;

namespace Rishvi.Modules.StudioForms.Api;

/// <summary>
/// Controller for managing studio in-use operations.
/// </summary>
[Route("api/studio-in-use")]
public class StudioInUseController : BaseController
{
    private readonly IStudioInUseService _studioInUseService;

    /// <summary>
    /// Initializes a new instance of the <see cref="StudioInUseController"/> class.
    /// </summary>
    /// <param name="studioInUseService">The service for studio in-use operations.</param>
    public StudioInUseController(IStudioInUseService studioInUseService)
    {
        _studioInUseService = studioInUseService;
    }

    /// <summary>
    /// Gets all studios in use.
    /// </summary>
    /// <returns>A list of all studios in use.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [StudioInUsePermission.Create])]
    public async Task<IActionResult> Get()
    {
        return Result(await _studioInUseService.GetAllStudioInUse());
    }

    /// <summary>
    /// Adds a studio to the in-use list.
    /// </summary>
    /// <param name="id">The ID of the studio to add.</param>
    /// <returns>The result of the add operation.</returns>
    [HttpGet, Route("add-studio-in-use/{id:Guid}")]
    public async Task<IActionResult> AddStudioInUse(Guid id)
    {
        return Result(await _studioInUseService.AddStudioInUse(id, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Removes a studio from the in-use list.
    /// </summary>
    /// <param name="id">The ID of the studio to remove.</param>
    /// <returns>The result of the remove operation.</returns>
    [HttpGet, Route("remove-studio-in-use/{id:Guid}")]
    public async Task<IActionResult> RemoveStudioInUse(Guid id)
    {
        return Result(await _studioInUseService.RemoveStudioInUse(id, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a list of studios in use based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria for listing studios in use.</param>
    /// <returns>A filtered list of studios in use.</returns>
    [HttpGet("studio-in-use-list")]
    [AuthorizeApiAdminUser(permissions: [StudioInUsePermission.List])]
    public async Task<IActionResult> StudioInUseList([FromQuery] StudioInUseFilterDto dto)
    {
        return Result(await _studioInUseService.ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes studios from the in-use list based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the studios to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [StudioInUsePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _studioInUseService.DeleteAsync(dto));
    }
}
