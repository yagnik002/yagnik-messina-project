using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Core.Encryption;

namespace Rishvi.Modules.AdminUsers.Data.Seed;

/// <summary>
/// Represents the seed data for the AdminUser entity.
/// </summary>
public class AdminUserSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminUserSeed"/> class.
    /// </summary>
    /// <param name="context">The database context to be used for seeding.</param>
    public AdminUserSeed(SqlContext context) : base(context)
    {
        OrderId = 3;
    }

    /// <summary>
    /// Seeds the AdminUser data into the database.
    /// </summary>
    public override void Seed()
    {
        // Check if any AdminUser already exists in the database.
        if (Context.Set<AdminUser>().Any())
        {
            return;
        }

        // Generate a salt and create a new AdminUser instance.
        var salt = SecurityHelper.GenerateSalt();
        var adminUserSpinx = new AdminUser()
        {
            Name = "Rishvi Admin",
            Email = "admin@rishvi.co.uk",
            Password = SecurityHelper.GenerateHash("Rishvi@123", salt),
            Salt = salt,
            CreatedAt = DateTime.Now,
            IsActive = true
        };

        // Add the new AdminUser to the context and save changes.
        Context.Set<AdminUser>().Add(adminUserSpinx);
        Context.SaveChanges();

        // Retrieve the administrator role from the context.
        var administratorRole = Context.Set<AdminRole>().FirstOrDefault(w => w.SystemName == "administrator");
        if (administratorRole == null)
        {
            return;
        }

        // Assign the administrator role to the new AdminUser.
        Context.Set<AdminUsersAdminRoles>().Add(new AdminUsersAdminRoles
        {
            AdminRoleId = administratorRole.Id,
            AdminUserId = adminUserSpinx.Id
        });

        // Save changes to the context.
        Context.SaveChanges();
    }
}
