using Rishvi.Modules.AdminRolePermissions.Data.Permissions;
using Rishvi.Modules.AdminRolePermissions.Models;

namespace Rishvi.Modules.AdminRolePermissions.Data.Seed;

/// <summary>
/// Represents the seed data for admin roles and permissions.
/// </summary>
public class AdminRoleSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminRoleSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public AdminRoleSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the admin roles and permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminRole>().Any())
        {
            CreateRoles();
        }

        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Admin Roles"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the default admin roles.
    /// </summary>
    public void CreateRoles()
    {
        var adminRole = new AdminRole()
        {
            Name = "Administrator",
            SystemName = "administrator"
        };

        Context.Set<AdminRole>().Add(adminRole);
        Context.SaveChanges();
    }

    /// <summary>
    /// Creates the default admin permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Admin Roles", AdminRolePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Admin Roles",
            AdminRolePermission.List, listPermission.Id, true);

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
