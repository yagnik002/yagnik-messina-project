namespace Rishvi.Modules.Users.Data.Seed;

/// <summary>
/// Represents the seed data for user permissions in the application.
/// </summary>
public class UserPermissionsSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserPermissionsSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context to be used for seeding data.</param>
    public UserPermissionsSeed(SqlContext context) : base(context)
    {
        OrderId = 520;
    }

    /// <summary>
    /// Seeds the user permissions data into the database.
    /// </summary>
    public override void Seed()
    {
    }
}
