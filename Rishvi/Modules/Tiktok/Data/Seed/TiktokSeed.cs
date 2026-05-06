using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Notes.Data.Permissions;

namespace Rishvi.Modules.Tiktok.Data.Seed;

/// <summary>
/// Represents the seed data for Tiktok permissions in the application.
/// </summary>
public class TiktokSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TiktokSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding data.</param>
    public TiktokSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Tiktok permissions data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Tiktok"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for Tiktok and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Tiktok", NotesPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Tiktok",
            NotesPermission.List, listPermission.Id, true);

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
