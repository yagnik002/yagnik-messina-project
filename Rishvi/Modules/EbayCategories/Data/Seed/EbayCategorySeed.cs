using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.EbayCategories.Data.Permissions;

namespace Rishvi.Modules.EbayCategories.Data.Seed;

/// <summary>
/// Represents the seed data for eBay categories in the database.
/// </summary>
public class EbayCategorySeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayCategorySeed"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public EbayCategorySeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the eBay categories data into the database.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Ebay Categories"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for eBay categories.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Ebay Categories", EbayCategoryPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Ebay Categories",
            EbayCategoryPermission.List, listPermission.Id, true);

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
