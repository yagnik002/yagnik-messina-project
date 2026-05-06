using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Notes.Data.Permissions;

namespace Rishvi.Modules.BrandTagsManagement.Data.Seed;

/// <summary>
/// Represents the seed data for BrandTags management.
/// </summary>
public class BrandTagsManagementSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BrandTagsManagementSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    public BrandTagsManagementSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the BrandTags management data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "BrandTags"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for BrandTags management.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("BrandTags", NotesPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("BrandTags",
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
