using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.EbayScrapeSettings.Data.Permissions;

namespace Rishvi.Modules.EbayScrapeSettings.Data.Seed;

/// <summary>
/// Represents the seed data for Ebay Scrape Settings.
/// </summary>
public class EbayScrapeSettingSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayScrapeSettingSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    public EbayScrapeSettingSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the Ebay Scrape Settings data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Ebay Scrape Setting"))
        {
            CreateAdminPermissions();
        }
    }

    /// <summary>
    /// Creates the admin permissions for Ebay Scrape Settings.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Ebay Scrape Setting", EbayScrapeSettingPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Ebay Scrape Setting",
            EbayScrapeSettingPermission.List, listPermission.Id, true);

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
