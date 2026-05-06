using Rishvi.Modules.AdminRolePermissions.Data.Permissions;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;
using Rishvi.Modules.AdminRolePermissions.Services;

namespace Rishvi.Modules.AdminRolePermissions.Controllers;

/// <summary>
/// Controller for managing admin permissions.
/// </summary>
[Route("admin/admin-permissions/api")]
public class AdminPermissionsController : BaseController
{
    private readonly IAdminPermissionService _adminPermissionService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminPermissionsController"/> class.
    /// </summary>
    /// <param name="adminPermissionService">The admin permission service.</param>
    public AdminPermissionsController(
        IAdminPermissionService adminPermissionService)
    {
        _adminPermissionService = adminPermissionService;
    }

    /// <summary>
    /// Gets all admin permissions.
    /// </summary>
    /// <returns>A list of all admin permissions.</returns>
    [HttpGet, Route("all")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.List])]
    public async Task<IActionResult> All()
    {
        return Result(await _adminPermissionService.GetAdminPermissionsAsync());
    }

    /// <summary>
    /// Gets a list of admin permissions based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of admin permissions.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.List])]
    public async Task<IActionResult> Get(AdminPermissionFilterDto dto)
    {
        return Result(await _adminPermissionService.ListAsync(dto));
    }

    /// <summary>
    /// Gets an admin permission by its ID.
    /// </summary>
    /// <param name="id">The ID of the admin permission.</param>
    /// <returns>The admin permission with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _adminPermissionService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new admin permission.
    /// </summary>
    /// <param name="dto">The admin permission data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.Create])]
    public async Task<IActionResult> Post([FromBody] AdminPermissionDto dto)
    {
        return Result(await _adminPermissionService.CreateAsync(dto));
    }

    /// <summary>
    /// Updates an existing admin permission.
    /// </summary>
    /// <param name="dto">The admin permission data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] AdminPermissionDto dto)
    {
        return Result(await _adminPermissionService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes admin permissions based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the admin permissions to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _adminPermissionService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Gets the sequence data for admin permissions.
    /// </summary>
    /// <returns>The sequence data for admin permissions.</returns>
    [HttpGet, Route("sequence")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.Edit])]
    public async Task<IActionResult> GetSequence()
    {
        return Result(await _adminPermissionService.GetSequenceDataAsync());
    }

    /// <summary>
    /// Saves the sequence data for admin permissions.
    /// </summary>
    /// <param name="data">The sequence data to save.</param>
    [HttpPost, Route("save-sequence")]
    [AuthorizeApiAdminUser([AdminPermissionPermission.Edit])]
    public async Task SaveSequence([FromBody] IList<AdminPermissionSequenceDto> data)
    {
        await _adminPermissionService.SaveSequenceDataAsync(data);
    }
}
