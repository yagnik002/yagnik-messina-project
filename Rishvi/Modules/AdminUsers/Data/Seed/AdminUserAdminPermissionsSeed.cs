using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminUsers.Data.Permissions;

namespace Rishvi.Modules.AdminUsers.Data.Seed;

/// <summary>
/// Represents the seed class for initializing admin user permissions in the database.
/// </summary>
public class AdminUserAdminPermissionsSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminUserAdminPermissionsSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public AdminUserAdminPermissionsSeed(SqlContext context) : base(context)
    {
        OrderId = 500;
    }

    /// <summary>
    /// Seeds the admin user permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Admin Users"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Admin Users", AdminUsersPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Admin Users",
            AdminUsersPermission.List, listPermission.Id, true);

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
