using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ReleaseNotes.Data.Permissions;

namespace Rishvi.Modules.ReleaseNotes.Data.Seed;

/// <summary>
/// Represents the seed data for Release Notes.
/// </summary>
public class ReleaseNotesSeed : BaseSeed
{
    /// <summary>
    /// The display name for the Release Notes.
    /// </summary>
    private const string DisplayName = "ReleaseNotes";

    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseNotesSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context to be used for seeding data.</param>
    public ReleaseNotesSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Release Notes data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == DisplayName))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the necessary admin permissions for Release Notes.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create(DisplayName, ReleaseNotesPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete(DisplayName,
            ReleaseNotesPermission.List, listPermission.Id, true);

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
