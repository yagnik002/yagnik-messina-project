using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Reasons.Data.Permissions;

namespace Rishvi.Modules.Reasons.Data.Seed;

/// <summary>
/// ReasonsSeed class is responsible for seeding the database with initial data for AdminPermissions related to "Reasons".
/// Inherits from BaseSeed.
/// </summary>
public class ReasonsSeed : BaseSeed
{
    /// <summary>
    /// The display name for the AdminPermission.
    /// </summary>
    private const string DisplayName = "Reasons";

    /// <summary>
    /// Initializes a new instance of the <see cref="ReasonsSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ReasonsSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the database with initial data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == DisplayName))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates and seeds the AdminPermissions for "Reasons".
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create(DisplayName, ReasonsPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete(DisplayName,
            ReasonsPermission.List, listPermission.Id, true);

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
