using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Services.Auth;

/// <summary>
/// Service for handling admin reset password.
/// </summary>
public interface IAdminResetPasswordService
{
    Task<bool> IsValidTokenAsync(
        string token);
    
    Task<Result> ResetPasswordAsync(
        string token, 
        AdminResetPasswordDto dto);
}
