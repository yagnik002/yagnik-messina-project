using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.LookUps.Data.Permissions;

namespace Rishvi.Modules.LookUps.Data.Seed;

/// <summary>
/// Represents the seed data for LookUp entities in the database.
/// </summary>
public class LookUpSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LookUpSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding.</param>
    public LookUpSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the LookUp data into the database if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Look Ups"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the necessary admin permissions for LookUp entities and updates the database.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Look Ups", LookUpPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Look Ups",
            LookUpPermission.List, listPermission.Id, true);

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
