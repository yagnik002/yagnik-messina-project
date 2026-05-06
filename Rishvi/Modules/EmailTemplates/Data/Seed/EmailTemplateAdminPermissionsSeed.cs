namespace Rishvi.Modules.EmailTemplates.Data.Seed;

/// <summary>
/// Represents the seed data for email template admin permissions.
/// </summary>
public class EmailTemplateAdminPermissionsSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailTemplateAdminPermissionsSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    public EmailTemplateAdminPermissionsSeed(SqlContext context) : base(context)
    {
        OrderId = 500;
    }

    /// <summary>
    /// Seeds the data.
    /// </summary>
    public override void Seed()
    {
    }
}
