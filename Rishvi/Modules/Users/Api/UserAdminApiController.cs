using Rishvi.Modules.Users.Data.Permissions;
using Rishvi.Modules.Users.Models.DTOs;
using Rishvi.Modules.Users.Services;

namespace Rishvi.Modules.Users.Api;

/// <summary>
/// Controller for managing user administration.
/// </summary>
[ApiController]
[Route("api/admin/users/v1")]
public class UserAdminApiController : BaseApiController
{
    private readonly IUserAdminService _userAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserAdminApiController"/> class.
    /// </summary>
    /// <param name="userAdminService">The user administration service.</param>
    public UserAdminApiController(IUserAdminService userAdminService)
    {
        _userAdminService = userAdminService;
    }

    /// <summary>
    /// Gets a list of users based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of users.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([UsersPermission.List])]
    public async Task<IActionResult> Get([FromQuery] UserAdminFilterDto dto)
    {
        return Result(await _userAdminService.ListAsync(dto));
    }

    /// <summary>
    /// Gets a user by their ID.
    /// </summary>
    /// <param name="id">The ID of the user.</param>
    /// <returns>The user with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser([UsersPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _userAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="dto">The user data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([UsersPermission.Create])]
    public async Task<IActionResult> Post([FromBody] UserAdminCreateDto dto)
    {
        return Result(await _userAdminService.CreateAsync(dto));
    }

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="dto">The user data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([UsersPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] UserAdminEditDto dto)
    {
        return Result(await _userAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Activates users based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the users to activate.</param>
    /// <returns>The result of the activation operation.</returns>
    [HttpPost, Route("active")]
    [AuthorizeApiAdminUser([UsersPermission.Edit])]
    public async Task<IActionResult> Active([FromBody] IdsDto dto)
    {
        return Result(await _userAdminService.ActiveAsync(dto));
    }

    /// <summary>
    /// Deactivates users based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the users to deactivate.</param>
    /// <returns>The result of the deactivation operation.</returns>
    [HttpPost, Route("inactive")]
    [AuthorizeApiAdminUser([UsersPermission.Edit])]
    public async Task<IActionResult> InActive([FromBody] IdsDto dto)
    {
        return Result(await _userAdminService.InActiveAsync(dto));
    }

    /// <summary>
    /// Deletes users based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the users to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([UsersPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _userAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Gets the Klaviyo email and token by email address.
    /// </summary>
    /// <param name="emailAddress">The email address.</param>
    /// <returns>The Klaviyo email and token.</returns>
    [HttpGet("get-email-and-token/{emailAddress}")]
    public async Task<IActionResult> GetKlaviyoEmailAndTokenByEmailId(string emailAddress)
    {
        return Result(await _userAdminService.GetKlaviyoEmailAndTokenByEmailIdAsync(emailAddress));
    }

    /// <summary>
    /// Updates the Klaviyo email and token by email address.
    /// </summary>
    /// <param name="dto">The user email data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("update-email-and-token")]
    public async Task<IActionResult> UpdateKlaviyoEmailAndTokenByEmailIdAsync([FromBody] UserAdminEmailDto dto)
    {
        return Result(await _userAdminService.UpdateKlaviyoEmailAndTokenByEmailIdAsync(dto));
    }
}
