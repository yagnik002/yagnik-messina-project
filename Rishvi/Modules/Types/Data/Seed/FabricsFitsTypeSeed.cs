using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Types.Data.Permissions;

namespace Rishvi.Modules.Types.Data.Seed;

/// <summary>
/// Represents the seed data for FabricsFitsType.
/// </summary>
public class FabricsFitsTypeSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FabricsFitsTypeSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public FabricsFitsTypeSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the FabricsFitsType data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "FabricsFits Type"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for FabricsFitsType.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("FabricsFits Type", FabricsFitsTypePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("FabricsFits Type",
            FabricsFitsTypePermission.List, listPermission.Id, true);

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
