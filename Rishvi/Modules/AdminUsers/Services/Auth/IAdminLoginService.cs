using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Services.Auth;


/// <summary>
/// Service for handling admin login.
/// </summary>
public interface IAdminLoginService
{
    Task<(Result result, 
        AdminUser adminUser, 
        List<LoginUserPermissions> permissions)> LoginAsync(
        AdminLoginDto dto);
    
    Task<Result> GetPermissionsAsync(
        Guid userId);
}
