using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ExpressionBuilder.Data.Permissions;

namespace Rishvi.Modules.ExpressionBuilder.Data.Seed;

/// <summary>
/// Represents a seed class for initializing "Expression For" admin permissions in the database.
/// </summary>
public class ExpressionForSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding.</param>
    public ExpressionForSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the "Expression For" admin permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Expression For"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates and seeds the "Expression For" admin permissions into the database.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Expression For", ExpressionForPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Expression For",
            ExpressionForPermission.List, listPermission.Id, true);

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
