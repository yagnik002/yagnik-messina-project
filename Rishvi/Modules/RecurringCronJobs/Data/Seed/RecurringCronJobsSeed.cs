using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.RecurringCronJobs.Data.Permissions;

namespace Rishvi.Modules.RecurringCronJobs.Data.Seed;
/// <summary>
/// Represents the seed data for RecurringCronJobs.
/// </summary>
public class RecurringCronJobsSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringCronJobsSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public RecurringCronJobsSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the RecurringCronJobs data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "RecurringCronJobs"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for RecurringCronJobs.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("RecurringCronJobs", RecurringCronJobsPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("RecurringCronJobs",
            RecurringCronJobsPermission.List, listPermission.Id, true);

        Context.Set<AdminPermission>().AddRange(insertUpdateDeletePermissions);
        Context.SaveChanges();

        foreach (var item in insertUpdateDeletePermissions)
        {
            var adminPermissionRepository1 = Context.Set<AdminPermission>().AsQueryable();
            NestedSet.SeedNode(adminPermissionRepository1, item);
            Context.Set<AdminPermission>().Update(listPermission);
            Context.SaveChanges();
        }

        UpdateAdministratorRoleWithPermissions(listPermission);
        UpdateAdministratorRoleWithPermissions(insertUpdateDeletePermissions);
    }
}
