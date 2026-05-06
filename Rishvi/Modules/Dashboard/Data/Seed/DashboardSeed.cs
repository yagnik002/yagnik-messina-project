using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.CategoryOptions.Data.Permissions;
using Rishvi.Modules.Dashboard.Data.Permissions;

namespace Rishvi.Modules.Dashboard.Data.Seed;

/// <summary>
/// Represents the seed data for the Dashboard module.
/// </summary>
public class DashboardSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DashboardSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context to be used for seeding data.</param>
    public DashboardSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Dashboard data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Dashboard"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for the Dashboard module and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Dashboard", DashboardPermission.AverageDailyStudioChart);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Dashboard",
            CategoryOptionPermission.List, listPermission.Id, true);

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
