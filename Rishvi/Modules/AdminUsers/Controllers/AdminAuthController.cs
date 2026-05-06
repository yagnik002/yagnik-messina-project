using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using Microsoft.IdentityModel.Tokens;

using Rishvi.Modules.AdminUsers.Models.DTOs;
using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.AdminUsers.Services.Auth;
using Rishvi.Modules.Core.Authorization;

namespace Rishvi.Modules.AdminUsers.Controllers;

/// <summary>
/// Controller for handling admin authentication related actions.
/// </summary>
[Route("admin/auth")]
public class AdminAuthController : BaseController
{
    private readonly IAdminLoginService _adminLoginService;
    private readonly IAdminForgotPasswordService _adminForgotPasswordService;
    private readonly IAdminResetPasswordService _adminResetPasswordService;
    private readonly IAdminUserService _adminUserService;
    private readonly JwtSettings _jwtSettings;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminAuthController"/> class.
    /// </summary>
    /// <param name="adminLoginService">Service for handling admin login.</param>
    /// <param name="adminForgotPasswordService">Service for handling admin forgot password.</param>
    /// <param name="adminResetPasswordService">Service for handling admin reset password.</param>
    /// <param name="adminUserService">Service for handling admin user operations.</param>
    /// <param name="jwtSettings">JWT settings for token generation.</param>
    public AdminAuthController(
        IAdminLoginService adminLoginService,
        IAdminForgotPasswordService adminForgotPasswordService,
        IAdminResetPasswordService adminResetPasswordService,
        IAdminUserService adminUserService,
        IOptions<JwtSettings> jwtSettings)
    {
        _adminLoginService = adminLoginService;
        _adminForgotPasswordService = adminForgotPasswordService;
        _adminResetPasswordService = adminResetPasswordService;
        _adminUserService = adminUserService;
        _jwtSettings = jwtSettings.Value;
    }

    /// <summary>
    /// Handles admin login.
    /// </summary>
    /// <param name="dto">Data transfer object containing login details.</param>
    /// <returns>Returns an IActionResult with the login result.</returns>
    [HttpPost, Route("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginDto dto)
    {
        (Result result, AdminUser adminUser, List<LoginUserPermissions> permissions) = await _adminLoginService.LoginAsync(dto);

        AdminLoginResponseDto loginResponse = new AdminLoginResponseDto();
        if (result.Success)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var permissionData = await _adminLoginService.GetPermissionsAsync(adminUser.Id);
            var isAdmin = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(adminUser.Id);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, adminUser.Name),
                new Claim("name", adminUser.Name),
                new Claim("id", adminUser.Id.ToString()),
                new Claim("permissions", JsonConvert.SerializeObject(permissionData.Data)),
                new Claim("iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, adminUser.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
             };

            var token = new JwtSecurityToken(
                _jwtSettings.Issuer,
                _jwtSettings.Issuer,
                claims,
                expires: DateTime.Now.Add(_jwtSettings.TokenLifeTime),
                signingCredentials: credentials);

            loginResponse.AuthorizationKey = new JwtSecurityTokenHandler().WriteToken(token);

            loginResponse.UserId = adminUser.Id;
            loginResponse.Name = adminUser.Name;
            loginResponse.Email = adminUser.Email;
            loginResponse.IsAdmin = isAdmin;
            loginResponse.Permissions = permissions;

            result.Data = loginResponse;
        }
        else
        {
            result.Data = null;
        }

        return Result(result);
    }

    /// <summary>
    /// Handles admin forgot password request.
    /// </summary>
    /// <param name="dto">Data transfer object containing forgot password details.</param>
    /// <returns>Returns an IActionResult with the forgot password result.</returns>
    [HttpPost, Route("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] AdminForgotPasswordDto dto)
    {
        return Result(await _adminForgotPasswordService.ForgotPasswordAsync(dto));
    }

    /// <summary>
    /// Handles admin reset password request.
    /// </summary>
    /// <param name="token">Token for resetting password.</param>
    /// <param name="dto">Data transfer object containing reset password details.</param>
    /// <returns>Returns an IActionResult with the reset password result.</returns>
    [HttpPost, Route("reset-password/{token}")]
    public async Task<IActionResult> ResetPassword(string token, [FromBody] AdminResetPasswordDto dto)
    {
        return Result(await _adminResetPasswordService.ResetPasswordAsync(token, dto));
    }

    /// <summary>
    /// Checks if the provided token is valid.
    /// </summary>
    /// <param name="token">Token to be validated.</param>
    /// <returns>Returns a boolean indicating whether the token is valid.</returns>
    [HttpGet, Route("is-valid/{token}")]
    public async Task<bool> IsValidToken(string token)
    {
        return await _adminResetPasswordService.IsValidTokenAsync(token);
    }
}
