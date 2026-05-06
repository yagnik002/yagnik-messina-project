using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Services.Auth;

/// <summary>
/// Service for handling admin forgot password.
/// </summary>
public interface IAdminForgotPasswordService
{
    Task<Result> ForgotPasswordAsync(
        AdminForgotPasswordDto dto);
}
