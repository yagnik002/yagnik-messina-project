using System.ComponentModel;

using Rishvi.Modules.AdminUsers.Data.Emails;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Core.Notifications;
using Rishvi.Modules.EmailTemplates.Services;

namespace Rishvi.Modules.AdminUsers.Notifications;

/// <summary>
/// Represents a notification for an admin user forgot password.
/// </summary>
public class AdminUserForgotPasswordNotification : Notification
{
    private readonly INotificationService _notificationService;

    public AdminUserForgotPasswordNotification(
        INotificationService notificationService) : base(notificationService)
    {
        _notificationService = notificationService;
    }

    #region Non-Async

    /// <summary>
    /// Prepares the notification.
    /// </summary>
    /// <param name="adminUser"></param>
    /// <returns></returns>
    public AdminUserForgotPasswordNotification Prepare(AdminUser adminUser)
    {
        EmailTemplate = _notificationService
            .ByEmailTemplateType(AdminUserEmail.AdminUserResetPassword);

        MailHelper.To(adminUser.Name, adminUser.Email);

        Variables.Add("ResetPasswordLink", "reset-password/" + adminUser.ForgotPasswordToken);

        return this;
    }

    /// <summary>
    /// Sends the notification after preparing it.
    /// </summary>
    /// <param name="adminUser"></param>
    /// <param name="isFront"></param>
    /// <returns></returns>
    [DisplayName("Forgot Password Notification")]
    public Result SendWithPrepare(AdminUser adminUser, bool isFront = true)
    {
        Prepare(adminUser)
            .SendAndForgetResponse(isFront);

        return new Result();
    }
    #endregion

    /// <summary>
    /// Prepares the notification asynchronously.
    /// </summary>
    /// <param name="adminUser"></param>
    /// <returns></returns>
    public async Task<AdminUserForgotPasswordNotification> PrepareAsync(AdminUser adminUser)
    {
        EmailTemplate = await _notificationService.ByEmailTemplateTypeAsync(AdminUserEmail.AdminUserResetPassword);

        MailHelper.To(adminUser.Name, adminUser.Email);

        Variables.Add("ResetPasswordLink", $"reset-password/{adminUser.ForgotPasswordToken}");

        return this;
    }

    /// <summary>
    /// Sends the notification after preparing it asynchronously.
    /// </summary>
    /// <param name="adminUser"></param>
    /// <param name="isFront"></param>
    /// <returns></returns>
    [DisplayName("Forgot Password Notification")]
    public async Task<Result> SendWithPrepareAsync(AdminUser adminUser, bool isFront = true)
    {
        var result = await PrepareAsync(adminUser);
        await result.SendAndForgetResponseAsync(isFront);
        return new Result();
    }
}
