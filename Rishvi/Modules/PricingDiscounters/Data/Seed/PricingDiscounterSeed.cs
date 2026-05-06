using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.PricingDiscounters.Data.Permissions;

namespace Rishvi.Modules.PricingDiscounters.Data.Seed;

/// <summary>
/// Represents the seed data for Pricing Discounter permissions.
/// </summary>
public class PricingDiscounterSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PricingDiscounterSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public PricingDiscounterSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Pricing Discounter permissions if they do not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Pricing Discounter"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for Pricing Discounter and updates the administrator role with these permissions.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Pricing Discounter", PricingDiscounterPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Pricing Discounter",
            PricingDiscounterPermission.List, listPermission.Id, true);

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

