using Rishvi.Modules.AdminUsers.Data.Emails;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.AdminUsers.Data.Seed;

/// <summary>
/// Represents a seed class for the Admin User Reset Password Email template.
/// </summary>
public class AdminUserResetPasswordEmailSeed : BaseSeed
{
    public AdminUserResetPasswordEmailSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Admin User Reset Password Email template into the database if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (Context.Set<EmailTemplate>().Any(s => s.EmailTemplateType == AdminUserEmail.AdminUserResetPassword))
        {
            return;
        }

        var content = ReadFile("AdminUsers", "AdminUserResetPassword.html");

        Context.Set<EmailTemplate>().Add(new EmailTemplate
        {
            Name = "Admin : Reset Password",
            EmailTemplateType = AdminUserEmail.AdminUserResetPassword,
            TemplateType = TemplateType.Admin,
            ToEmails = new List<EmailClass> { new EmailClass() { Email = "contact@rishvi.co.uk" } },
            Subject = "Password Reset Request on {%WebsiteName%}",
            Content = content,
            IsActive = true,
            HideEmailSection = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        });

        Context.SaveChanges();
    }
}
