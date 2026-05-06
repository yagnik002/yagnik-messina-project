using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Sizes.Data.Permissions;

namespace Rishvi.Modules.Sizes.Data.Seed;

/// <summary>
/// Represents the seed data for the Size module.
/// </summary>
public class SizeSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SizeSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public SizeSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Size module data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Sizes"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for the Size module.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Sizes", SizePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Sizes",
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
