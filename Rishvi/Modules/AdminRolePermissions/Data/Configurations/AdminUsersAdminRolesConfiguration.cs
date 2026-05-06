using Rishvi.Modules.AdminRolePermissions.Models;

namespace Rishvi.Modules.AdminRolePermissions.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AdminUsersAdminRoles"/>.
/// </summary>
public class AdminUsersAdminRolesConfiguration : Core.Data.IEntityTypeConfiguration<AdminUsersAdminRoles>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="AdminUsersAdminRoles"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<AdminUsersAdminRoles> builder)
    {
        builder
            .HasKey(t => new { t.AdminUserId, t.AdminRoleId });
    }
}
