using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.CategoryOptions.Data.Permissions;

namespace Rishvi.Modules.CategoryOptions.Data.Seed;

/// <summary>
/// Represents the seed data for Category Options in the database.
/// </summary>
public class CategoryOptionSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryOptionSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public CategoryOptionSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Category Options data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Category Options"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the necessary admin permissions for Category Options and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Category Options", CategoryOptionPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Category Options",
            CategoryOptionPermission.List, listPermission.Id, true);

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
