using Rishvi.Modules.AdminUsers.Models.DTOs;
using Rishvi.Modules.AdminUsers.Validators;
using Rishvi.Modules.Core.Encryption;

namespace Rishvi.Modules.AdminUsers.Services.Auth;

/// <summary>
/// Service for handling admin reset password.
/// </summary>
public class AdminResetPasswordService : IAdminResetPasswordService
{
    private readonly IRepository<AdminUser> _adminUserRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AdminResetPasswordService(
        IRepository<AdminUser> adminUserRepository,
        IUnitOfWork unitOfWork)
    {
        _adminUserRepository = adminUserRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Checks if the token is valid.
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<bool> IsValidTokenAsync(string token)
    {
        return !string.IsNullOrEmpty(token) &&
               await _adminUserRepository
                    .AsNoTracking()
                    .AnyAsync(w => w.ForgotPasswordToken == token && w.IsActive);
    }

    /// <summary>
    /// Handles the reset password process.
    /// </summary>
    /// <param name="token"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ResetPasswordAsync(string token, AdminResetPasswordDto dto)
    {
        var validator = new AdminResetPasswordValidator();

        var result = await validator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var adminUser = await _adminUserRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(w =>
                w.Email == dto.Email && w.ForgotPasswordToken == token && w.IsActive);

        if (adminUser == null)
        {
            await result.SetErrorAsync(Messages.InvalidForgotPasswordToken);
            await result.SetBlankRedirectAsync();
            return result;
        }

        await SetNewPasswordAsync(adminUser, dto.Password);

        await result.SetBlankRedirectAsync();
        await result.SetSuccessAsync(Messages.SuccessResetPassword);
        return result;
    }

    /// <summary>
    /// Sets the new password for the admin user.
    /// </summary>
    /// <param name="adminUser"></param>
    /// <param name="newPassword"></param>
    /// <returns></returns>
    private async Task SetNewPasswordAsync(AdminUser adminUser, string newPassword)
    {
        adminUser.Salt = SecurityHelper.GenerateSalt();
        adminUser.Password = SecurityHelper.GenerateHash(newPassword, adminUser.Salt);

        adminUser.ForgotPasswordToken = null;
        adminUser.WrongPasswordAttempt = 0;
        adminUser.AccountLockedOn = null;

        await _adminUserRepository.UpdateAsync(adminUser);
        await _unitOfWork.CommitAsync();
    }
}
