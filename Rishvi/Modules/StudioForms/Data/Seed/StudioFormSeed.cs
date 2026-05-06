using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.StudioForms.Data.Permissions;

namespace Rishvi.Modules.StudioForms.Data.Seed;

/// <summary>
/// Represents the seed data for Studio Forms in the application.
/// </summary>
public class StudioFormSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding data.</param>
    public StudioFormSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Studio Forms data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Studio Forms"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the necessary admin permissions for Studio Forms and updates the database.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Studio Forms", StudioFormPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Studio Forms",
            StudioFormPermission.List, listPermission.Id, true);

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
