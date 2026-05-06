using Rishvi.Modules.Users.Services;

namespace Rishvi.Modules.Users.Api;

/// <summary>
/// Controller for managing user-related operations.
/// </summary>
[ApiController]
[Route("api/users/v1")]
public class UserApiController : BaseApiController
{
    private readonly IUserService _userService;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserApiController"/> class.
    /// </summary>
    /// <param name="userService">The user service.</param>
    public UserApiController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Installs the app for a user based on the provided token.
    /// </summary>
    /// <param name="token">The token for user authentication.</param>
    /// <returns>The result of the installation operation.</returns>
    [HttpGet, Route("install-user-app")]
    public ActionResult InstallAppUser(string token)
    {
        return Result(_userService.InstallAppUser(token));
    }
}
