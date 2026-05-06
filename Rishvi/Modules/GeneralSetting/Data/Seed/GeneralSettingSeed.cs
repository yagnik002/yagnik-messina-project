using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.GeneralSetting.Data.Permissions;
using Rishvi.Modules.Sizes.Data.Permissions;

namespace Rishvi.Modules.GeneralSetting.Data.Seed;

/// <summary>
/// Represents the seed data for general settings in the application.
/// </summary>
public class GeneralSettingSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GeneralSettingSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context to be used for seeding data.</param>
    public GeneralSettingSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the general settings data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "GeneralSettings"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for general settings and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("GeneralSettings", GeneralSettingPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("GeneralSettings",
            SizePermission.List, listPermission.Id, true);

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
