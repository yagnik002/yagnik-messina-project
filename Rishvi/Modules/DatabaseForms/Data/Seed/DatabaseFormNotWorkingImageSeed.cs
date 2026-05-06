using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.DatabaseForms.Data.Permissions;

namespace Rishvi.Modules.DatabaseForms.Data.Seed;

/// <summary>
/// Represents the seed data for the "Database Form Not Working Images" permissions in the database.
/// </summary>
public class DatabaseFormNotWorkingImageSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseFormNotWorkingImageSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding data.</param>
    public DatabaseFormNotWorkingImageSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the "Database Form Not Working Images" permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Database Form Not Working Images"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the necessary admin permissions for "Database Form Not Working Images" and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Database Form Not Working Images", DatabaseFormNotWorkingImagePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Database Form Not Working Images",
            DatabaseFormNotWorkingImagePermission.List, listPermission.Id, true);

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
