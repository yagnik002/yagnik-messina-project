using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.StudioForms.Data.Permissions;

namespace Rishvi.Modules.StudioForms.Data.Seed;

/// <summary>
/// Represents the seed data for the "Studio In Use" permissions in the application.
/// </summary>
public class StudioInUseSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioInUseSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding data.</param>
    public StudioInUseSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the "Studio In Use" permissions if they do not already exist in the database.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Studio In Use"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the "Studio In Use" admin permissions and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Studio In Use", StudioInUsePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Studio In Use",
            StudioInUsePermission.List, listPermission.Id, true);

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
