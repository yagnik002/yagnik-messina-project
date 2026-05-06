using Rishvi.Modules.AdminUsers.Data.Permissions;
using Rishvi.Modules.AdminUsers.Models.DTOs;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.AdminUsers.Controllers;

/// <summary>
/// Controller for managing admin users.
/// </summary>
[Route("admin/admin-users/api")]
public class AdminUsersController : BaseController
{
    private readonly IAdminUserService _adminUserService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminUsersController"/> class.
    /// </summary>
    /// <param name="adminUserService">The admin user service.</param>
    public AdminUsersController(
        IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    /// <summary>
    /// Gets a list of admin users based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of admin users.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([AdminUsersPermission.List])]
    public async Task<IActionResult> Get([FromQuery] AdminUserFilterDto dto)
    {
        return Result(await _adminUserService.ListAsync(dto));
    }

    /// <summary>
    /// Gets an admin user by its ID.
    /// </summary>
    /// <param name="id">The ID of the admin user.</param>
    /// <returns>The admin user with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _adminUserService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new admin user.
    /// </summary>
    /// <param name="dto">The admin user data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Create])]
    public async Task<IActionResult> Post([FromBody] AdminUserCreateDto dto)
    {
        return Result(await _adminUserService.CreateAsync(dto));
    }

    /// <summary>
    /// Updates an existing admin user.
    /// </summary>
    /// <param name="dto">The admin user data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] AdminUserEditDto dto)
    {
        return Result(await _adminUserService.EditAsync(dto));
    }

    /// <summary>
    /// Activates admin users based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the admin users to activate.</param>
    /// <returns>The result of the activation operation.</returns>
    [HttpPost, Route("active")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> Active([FromBody] IdsDto dto)
    {
        return Result(await _adminUserService.ActiveAsync(dto));
    }

    /// <summary>
    /// Deactivates admin users based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the admin users to deactivate.</param>
    /// <returns>The result of the deactivation operation.</returns>
    [HttpPost, Route("inactive")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> InActive([FromBody] IdsDto dto)
    {
        return Result(await _adminUserService.InActiveAsync(dto));
    }

    /// <summary>
    /// Deletes admin users based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the admin users to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _adminUserService.DeleteAsync(dto));
    }

    /// <summary>
    /// Gets the edit profile data for an admin user by its ID.
    /// </summary>
    /// <param name="id">The ID of the admin user.</param>
    /// <returns>The edit profile data for the admin user with the specified ID.</returns>
    [HttpGet, Route("edit-profile/{id:Guid}")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> EditProfile(Guid id)
    {
        return Result(await _adminUserService.GetEditProfileAsync(id));
    }

    /// <summary>
    /// Saves the edit profile data for an admin user.
    /// </summary>
    /// <param name="dto">The edit profile data transfer object.</param>
    /// <returns>The result of the save operation.</returns>
    [HttpPost, Route("edit-profile")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> EditProfile([FromBody] AdminEditProfileDto dto)
    {
        return Result(await _adminUserService.SaveEditProfileAsync(dto));
    }

    /// <summary>
    /// Gets the change password data for an admin user by its ID.
    /// </summary>
    /// <param name="id">The ID of the admin user.</param>
    /// <returns>The change password data for the admin user with the specified ID.</returns>
    [HttpGet, Route("change-password/{id:Guid}")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> ChangePassword(Guid id)
    {
        return Result(await _adminUserService.GetChangePasswordAsync(id));
    }

    /// <summary>
    /// Saves the change password data for an admin user.
    /// </summary>
    /// <param name="dto">The change password data transfer object.</param>
    /// <returns>The result of the save operation.</returns>
    [HttpPost, Route("change-password")]
    [AuthorizeApiAdminUser([AdminUsersPermission.Edit])]
    public async Task<IActionResult> ChangePassword([FromBody] AdminChangePasswordDto dto)
    {
        return Result(await _adminUserService.SaveChangePasswordAsync(dto));
    }

    /// <summary>
    /// Gets all active admin users.
    /// </summary>
    /// <returns>A list of all active admin users.</returns>
    [HttpGet, Route("get-all-active-users")]
    public async Task<IActionResult> GetAllActiveUsers()
    {
        return Result(await _adminUserService.GetAllActiveUsers());
    }

    /// <summary>
    /// Gets other users based on the provided ID.
    /// </summary>
    /// <param name="id">The ID of the user.</param>
    /// <returns>The other user with the specified ID.</returns>
    [HttpGet, Route("get-other-users/{id:Guid}")]
    public async Task<IActionResult> GetOtherUser(Guid id)
    {
        return Result(await _adminUserService.GetOtherUser(id));
    }

    /// <summary>
    /// Checks if the logged-in user is an administrator.
    /// </summary>
    /// <param name="id">The ID of the user.</param>
    /// <returns>A boolean indicating whether the logged-in user is an administrator.</returns>
    [HttpGet, Route("check-loggedin-user/{id:Guid}")]
    public async Task<IActionResult> CheckloginUser(Guid id)
    {
        bool isAdmin = _adminUserService.Check_LoggedInUserIsAdministratorOrNot(id);
        return Result(await new Result().SetDataAsync(isAdmin));
    }
}
