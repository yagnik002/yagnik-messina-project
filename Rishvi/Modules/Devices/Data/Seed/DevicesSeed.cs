using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Devices.Data.Permissions;

namespace Rishvi.Modules.Devices.Data.Seed;

/// <summary>
/// DevicesSeed class is responsible for seeding the database with initial data for AdminPermissions related to "Devices".
/// Inherits from BaseSeed.
/// </summary>
public class DevicesSeed : BaseSeed
{
    /// <summary>
    /// The display name for the AdminPermission.
    /// </summary>
    private const string DisplayName = "Devices";

    /// <summary>
    /// Initializes a new instance of the <see cref="DevicesSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public DevicesSeed(SqlContext context) : base(context) { }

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
        var listPermission = AdminPermission.Create(DisplayName, DevicesPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete(DisplayName,
            DevicesPermission.List, listPermission.Id, true);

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
