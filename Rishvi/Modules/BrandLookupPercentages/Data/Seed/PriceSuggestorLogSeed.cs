using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.BrandLookupPercentages.Data.Permissions;

namespace Rishvi.Modules.BrandLookupPercentages.Data.Seed;

/// <summary>
/// Represents the seed data for the Price Suggestor Log.
/// </summary>
public class PriceSuggestorLogSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PriceSuggestorLogSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public PriceSuggestorLogSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Price Suggestor Log data if it does not already exist.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Price Suggestor Log"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for the Price Suggestor Log.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Price Suggestor Log", PriceSuggestorLogPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        UpdateAdministratorRoleWithPermissions(listPermission);
    }
}
