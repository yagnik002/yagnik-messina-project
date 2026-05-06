using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.ShopifyPricingDiscounters.Data.Permissions;

namespace Rishvi.Modules.ShopifyDescriptionLabels.Data.Seed;

/// <summary>
/// Represents the seed data for Shopify Pricing Discounter.
/// </summary>
public class ShopifyShopifyPricingDiscounterSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShopifyShopifyPricingDiscounterSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ShopifyShopifyPricingDiscounterSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Shopify Pricing Discounter data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Shopify Pricing Discounter"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for Shopify Pricing Discounter.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Shopify Pricing Discounter", ShopifyPricingDiscounterPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Shopify Pricing Discounter",
            ShopifyPricingDiscounterPermission.List, listPermission.Id, true);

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

