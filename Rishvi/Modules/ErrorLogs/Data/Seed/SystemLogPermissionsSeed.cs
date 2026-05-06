namespace Rishvi.Modules.ErrorLogs.Data.Seed;

/// <summary>
/// Represents a seed class for initializing system log permissions in the database.
/// Inherits from the <see cref="BaseSeed"/> class.
/// </summary>
public class SystemLogPermissionsSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SystemLogPermissionsSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding.</param>
    public SystemLogPermissionsSeed(SqlContext context) : base(context)
    {
        OrderId = 520;
    }

    /// <summary>
    /// Seeds the system log permissions into the database.
    /// </summary>

    public override void Seed()
    {
       
    }
}
