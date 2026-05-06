using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.BrandLookupPercentages.Data.Permissions;

namespace Rishvi.Modules.BrandLookupPercentages.Data.Seed;

/// <summary>
/// Represents the seed data for Brand Lookup Percentages.
/// </summary>
public class BrandLookupPercentageSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BrandLookupPercentageSeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public BrandLookupPercentageSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Brand Lookup Percentages data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Brand Lookup Percentages"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for Brand Lookup Percentages.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Brand Lookup Percentages", BrandLookupPercentagePermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Brand Lookup Percentages",
            BrandLookupPercentagePermission.List, listPermission.Id, true);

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
