using Rishvi.Modules.AdminRolePermissions.Models;


namespace Rishvi.Modules.AdminRolePermissions.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AdminRolesAdminPermissions"/>.
/// </summary>
public class AdminRolesAdminPermissionsConfiguration : Core.Data.IEntityTypeConfiguration<AdminRolesAdminPermissions>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="AdminRolesAdminPermissions"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<AdminRolesAdminPermissions> builder)
    {
        builder
            .HasKey(t => new { t.AdminRoleId, t.AdminPermissionId });
    }
}
