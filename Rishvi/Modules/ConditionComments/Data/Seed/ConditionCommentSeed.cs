using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ConditionComments.Data.Permissions;

namespace Rishvi.Modules.ConditionComments.Data.Seed;

/// <summary>
/// Represents the seed data for condition comments.
/// </summary>
public class ConditionCommentSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConditionCommentSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    public ConditionCommentSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the condition comments data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Condition Comment"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for condition comments.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Condition Comment", ConditionCommentPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Condition Comment",
            ConditionCommentPermission.List, listPermission.Id, true);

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
