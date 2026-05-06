using Rishvi.Modules.AdminUsers.Data.Emails;
using Rishvi.Modules.AdminUsers.Models.DTOs;
using Rishvi.Modules.AdminUsers.Notifications;
using Rishvi.Modules.AdminUsers.Validators;
using Rishvi.Modules.EmailTemplates.Services;

namespace Rishvi.Modules.AdminUsers.Services.Auth;

/// <summary>
/// Service for handling admin forgot password.
/// </summary>
public class AdminForgotPasswordService : IAdminForgotPasswordService
{
    private readonly IRepository<AdminUser> _adminUserRepository;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly AdminUserForgotPasswordNotification _adminUserForgotPasswordNotification;
    private readonly IUnitOfWork _unitOfWork;

    public AdminForgotPasswordService(
        IRepository<AdminUser> adminUserRepository,
        IEmailTemplateService emailTemplateService,
        AdminUserForgotPasswordNotification adminUserForgotPasswordNotification,
        IUnitOfWork unitOfWork)
    {
        _adminUserRepository = adminUserRepository;
        _emailTemplateService = emailTemplateService;
        _adminUserForgotPasswordNotification = adminUserForgotPasswordNotification;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Handles the forgot password process.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ForgotPasswordAsync(AdminForgotPasswordDto dto)
    {
        var validator = new AdminForgotPasswordValidator();

        var result = await validator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var adminUser = await _adminUserRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.IsActive && w.Email == dto.Email);

        var isResetPasswordTemplateActive = await _emailTemplateService
        .IsEmailTemplateActiveAsync(AdminUserEmail.AdminUserResetPassword);

        if (adminUser != null && isResetPasswordTemplateActive)
        {
            await GenerateAndSaveForgotPasswordTokenAsync(adminUser);
            await _adminUserForgotPasswordNotification.SendWithPrepareAsync(adminUser, false);
        }

        result = await ForgotPasswordResponseAsync(dto.Email);

        return result;
    }

    /// <summary>
    /// Generates and saves the forgot password token.
    /// </summary>
    /// <param name="adminUser"></param>
    /// <returns></returns>
    private async Task<string> GenerateAndSaveForgotPasswordTokenAsync(AdminUser adminUser)
    {
        var passwordResetToken = Core.Helpers.StringHelper.RandomString(12);

        adminUser.ForgotPasswordToken = passwordResetToken;

        await _adminUserRepository.UpdateAsync(adminUser);
        await _unitOfWork.CommitAsync();

        return passwordResetToken;
    }

    /// <summary>
    /// Sends the forgot password response.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    private static async Task<Result> ForgotPasswordResponseAsync(string email)
    {
        return await new Result().SetSuccessAsync(
            $"If there is an account associated with {email} you will receive an email with a link to reset your password.");
    }
}
