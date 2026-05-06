using Rishvi.Modules.EmailTemplates.Data.Emails;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Data.Seed;

/// <summary>
/// Represents the seed data for email template layouts.
/// </summary>
public class EmailTemplateLayoutSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailTemplateLayoutSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public EmailTemplateLayoutSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the email template layouts.
    /// </summary>
    public override void Seed()
    {
        Layout();
        AdminLayout();
        Context.SaveChanges();
    }

    /// <summary>
    /// Seeds the user email template layout if it does not already exist.
    /// </summary>
    private void Layout()
    {
        if (Context.Set<EmailTemplate>().Any(s => s.EmailTemplateType == EmailTemplateEmail.Layout))
        {
            return;
        }

        var content = ReadFile("EmailTemplates", "Layout.html");
        Context.Set<EmailTemplate>().Add(new EmailTemplate
        {
            Name = "Layout",
            EmailTemplateType = EmailTemplateEmail.Layout,
            Subject = "-",
            Content = content,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            TemplateType = TemplateType.User,
            ToEmails = new List<EmailClass>(),
            CcEmails = new List<EmailClass>(),
            BccEmails = new List<EmailClass>(),
            IsActive = true
        });
    }

    /// <summary>
    /// Seeds the admin email template layout if it does not already exist.
    /// </summary>
    private void AdminLayout()
    {
        if (Context.Set<EmailTemplate>().Any(s => s.EmailTemplateType == EmailTemplateEmail.AdminLayout))
        {
            return;
        }

        var content = ReadFile("EmailTemplates", "AdminLayout.html");

        Context.Set<EmailTemplate>().Add(new EmailTemplate
        {
            Name = "Admin : Layout",
            EmailTemplateType = EmailTemplateEmail.AdminLayout,
            Subject = "-",
            Content = content,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            TemplateType = TemplateType.Admin,
            ToEmails = new List<EmailClass> { new EmailClass() { Email = "" } },
            CcEmails = new List<EmailClass>(),
            BccEmails = new List<EmailClass>(),
            IsActive = true
        });
    }
}
