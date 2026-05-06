using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Types.Data.Permissions;

namespace Rishvi.Modules.Types.Data.Seed;

/// <summary>
/// Represents the seed data for the Features Type in the database.
/// </summary>
public class FeaturesTypeSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FeaturesTypeSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding.</param>
    public FeaturesTypeSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Features Type data into the database if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Features Type"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the necessary admin permissions for the Features Type and updates the database.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Features Type", FeaturesTypePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Features Type",
            FeaturesTypePermission.List, listPermission.Id, true);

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
