using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Notes.Data.Permissions;

namespace Rishvi.Modules.Notes.Data.Seed;

/// <summary>
/// Represents the seed data for Notes module.
/// </summary>
public class NotesSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotesSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context to be used for seeding data.</param>
    public NotesSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Notes module data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Notes"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for the Notes module.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Notes", NotesPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Notes",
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
