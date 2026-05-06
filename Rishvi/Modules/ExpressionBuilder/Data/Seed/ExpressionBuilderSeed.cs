using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ExpressionBuilder.Data.Permissions;

namespace Rishvi.Modules.ExpressionBuilder.Data.Seed;

/// <summary>
/// Represents the seed data for the Expression Builder module.
/// </summary>
public class ExpressionBuilderSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ExpressionBuilderSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the data for the Expression Builder module.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Expression Builder"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for the Expression Builder module.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Expression Builder", ExpressionBuilderPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Expression Builder",
            ExpressionBuilderPermission.List, listPermission.Id, true);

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
