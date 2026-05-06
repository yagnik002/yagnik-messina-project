using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ExpressionBuilder.Data.Permissions;

namespace Rishvi.Modules.ExpressionBuilder.Data.Seed;

/// <summary>
/// Represents the seed data for the Expression Builder Tran permissions.
/// </summary>
public class ExpressionBuilderTranSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderTranSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ExpressionBuilderTranSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Expression Builder Tran permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Expression Builder Tran"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for the Expression Builder Tran and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Expression Builder Tran", ExpressionBuilderTranPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Expression Builder Tran",
            ExpressionBuilderTranPermission.List, listPermission.Id, true);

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
