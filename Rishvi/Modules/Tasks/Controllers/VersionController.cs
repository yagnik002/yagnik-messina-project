using Rishvi.Modules.Tasks.Data.Permission;
using Rishvi.Modules.Tasks.Models.DTOs;
using Rishvi.Modules.Tasks.Services;

using Version = Rishvi.Modules.Tasks.Models.Version;

namespace Rishvi.Modules.Tasks.Controllers;

/// <summary>
/// Controller for managing version information.
/// </summary>
[Route("api/version")]
public class VersionController : BaseController
{
    private readonly IVersionService _versionService;

    /// <summary>
    /// Initializes a new instance of the <see cref="VersionController"/> class.
    /// </summary>
    /// <param name="versionService">The version service.</param>
    public VersionController(
        IVersionService versionService)
    {
        _versionService = versionService;
    }

    /// <summary>
    /// Gets a list of versions based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of versions.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([VersionPermission.List])]
    public async Task<IActionResult> Get([FromQuery] VersionFilterDto dto)
    {
        return Result(await _versionService.GetVersionsAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a version by its ID.
    /// </summary>
    /// <param name="id">The ID of the version.</param>
    /// <returns>The version with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [VersionPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _versionService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates an existing version.
    /// </summary>
    /// <param name="dto">The version data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPost, Route("edit")]
    [AuthorizeApiAdminUser([VersionPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] Version dto)
    {
        return Result(await _versionService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes versions based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the versions to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([VersionPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _versionService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates a new version.
    /// </summary>
    /// <param name="dto">The version data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([VersionPermission.Create])]
    public async Task<IActionResult> Post([FromBody] Version dto)
    {
        return Result(await _versionService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    

    /// <summary>
    /// Edits and deletes a version based on the provided IDs.
    /// </summary>
    /// <param name="id">The ID of the version to edit.</param>
    /// <param name="deleteId">The ID of the version to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-version")]
    [AuthorizeApiAdminUser(permissions: [VersionPermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _versionService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets the current version.
    /// </summary>
    /// <returns>The current version.</returns>
    [HttpPost, Route("get-current-version")]
    [AuthorizeApiAdminUser(permissions: [VersionPermission.Edit])]
    public async Task<IActionResult> GetCurrentVersion()
    {
        return Result(await _versionService.GetCurrentVersion());
    }
}
