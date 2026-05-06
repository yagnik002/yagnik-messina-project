using Rishvi.Modules.AdminRolePermissions.Data.Permissions;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;
using Rishvi.Modules.AdminRolePermissions.Services;

namespace Rishvi.Modules.AdminRolePermissions.Controllers;

/// <summary>
/// Controller for managing admin roles.
/// </summary>
[Route("admin/admin-roles/api")]
public class AdminRolesController : BaseController
{
    private readonly IAdminRoleService _adminRoleService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminRolesController"/> class.
    /// </summary>
    /// <param name="adminRoleService">The admin role service.</param>
    public AdminRolesController(
        IAdminRoleService adminRoleService)
    {
        _adminRoleService = adminRoleService;
    }

    /// <summary>
    /// Gets all admin roles.
    /// </summary>
    /// <returns>A list of all admin roles.</returns>
    [HttpGet, Route("all")]
    [AuthorizeApiAdminUser([AdminRolePermission.List])]
    public async Task<IActionResult> All()
    {
        return Result(await _adminRoleService.GetRolesAsync());
    }

    /// <summary>
    /// Gets a list of admin roles based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of admin roles.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([AdminRolePermission.List])]
    public async Task<IActionResult> Get([FromQuery] AdminRoleFilterDto dto)
    {
        return Result(await _adminRoleService.ListAsync(dto));
    }

    /// <summary>
    /// Gets an admin role by its ID.
    /// </summary>
    /// <param name="id">The ID of the admin role.</param>
    /// <returns>The admin role with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser([AdminRolePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _adminRoleService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new admin role.
    /// </summary>
    /// <param name="dto">The admin role data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([AdminRolePermission.Create])]
    public async Task<IActionResult> Post([FromBody] AdminRoleCreateDto dto)
    {
        return Result(await _adminRoleService.CreateAsync(dto));
    }

    /// <summary>
    /// Updates an existing admin role.
    /// </summary>
    /// <param name="dto">The admin role data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([AdminRolePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] AdminRoleEditDto dto)
    {
        return Result(await _adminRoleService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes admin roles based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the admin roles to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([AdminRolePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _adminRoleService.DeleteAsync(dto.Ids));
    }
}
