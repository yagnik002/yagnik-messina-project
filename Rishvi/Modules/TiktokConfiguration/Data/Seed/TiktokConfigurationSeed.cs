using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.TiktokConfiguration.Data.Permissions;

namespace Rishvi.Modules.TiktokConfiguration.Data.Seed;

/// <summary>
/// Represents the seed data for Tiktok configuration permissions.
/// </summary>
public class TiktokConfigurationSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TiktokConfigurationSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TiktokConfigurationSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Tiktok configuration permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Tiktok Configuration"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for Tiktok configuration and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Tiktok Configuration", TiktokConfigurationPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Tiktok Configuration",
            TiktokConfigurationPermission.List, listPermission.Id, true);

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

