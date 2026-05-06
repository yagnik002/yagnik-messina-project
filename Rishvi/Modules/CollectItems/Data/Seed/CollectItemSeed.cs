using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.CollectItems.Data.Permissions;

namespace Rishvi.Modules.CollectItems.Data.Seed;

/// <summary>
/// Represents the seed data for CollectItems.
/// </summary>
public class CollectItemSeed : BaseSeed
{
    /// <summary>
    /// The display name for the CollectItems permissions.
    /// </summary>
    private const string DisplayName = "CollectItems";

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectItemSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public CollectItemSeed(SqlContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Seeds the CollectItems data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == DisplayName))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for CollectItems and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission
            .Create(DisplayName, CollectItemPermission.List);

        Context.Set<AdminPermission>()
            .Add(listPermission);

        Context.SaveChanges();

        var adminPermissionRepository = Context
            .Set<AdminPermission>()
            .AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission
            .CreateInsertUpdateDelete(
                DisplayName,
                CollectItemPermission.List,
                listPermission.Id,
                true);

        Context.Set<AdminPermission>()
            .AddRange(insertUpdateDeletePermissions);

        Context.SaveChanges();

        foreach (var item in insertUpdateDeletePermissions)
        {
            var adminPermissionRepository1 = Context
                .Set<AdminPermission>()
                .AsQueryable();

            NestedSet.SeedNode(adminPermissionRepository1, item);
            Context.Set<AdminPermission>().Update(listPermission);
            Context.SaveChanges();
        }

        UpdateAdministratorRoleWithPermissions(listPermission);
        UpdateAdministratorRoleWithPermissions(insertUpdateDeletePermissions);
    }
}
