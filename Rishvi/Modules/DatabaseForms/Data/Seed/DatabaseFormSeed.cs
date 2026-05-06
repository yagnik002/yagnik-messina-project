using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.DatabaseForms.Data.Permissions;

namespace Rishvi.Modules.DatabaseForms.Data.Seed;

/// <summary>
/// Represents the seed data for database forms.
/// </summary>
public class DatabaseFormSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseFormSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    public DatabaseFormSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the database with initial data for database forms.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Database Forms"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for database forms.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Database Forms", DatabaseFormPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Database Forms",
            DatabaseFormPermission.List, listPermission.Id, true);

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
