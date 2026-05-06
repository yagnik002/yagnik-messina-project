using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ExpressionBuilder.Data.Permissions;

namespace Rishvi.Modules.ExpressionBuilder.Data.Seed;

/// <summary>
/// Represents the seed data for the "Expression For Applicable Field" permissions.
/// </summary>
public class ExpressionForApplicableFieldSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForApplicableFieldSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ExpressionForApplicableFieldSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the "Expression For Applicable Field" permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Expression For Applicable Field"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the "Expression For Applicable Field" permissions and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Expression For Applicable Field", ExpressionForApplicableFieldPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Expression For Applicable Field",
            ExpressionForApplicableFieldPermission.List, listPermission.Id, true);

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
