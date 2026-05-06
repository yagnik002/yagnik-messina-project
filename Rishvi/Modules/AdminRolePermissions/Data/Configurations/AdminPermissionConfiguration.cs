using Rishvi.Modules.AdminRolePermissions.Models;

namespace Rishvi.Modules.AdminRolePermissions.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AdminPermission"/>.
/// </summary>
public class AdminPermissionConfiguration : Core.Data.IEntityTypeConfiguration<AdminPermission>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="AdminPermission"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<AdminPermission> builder)
    {
        builder
          .Property(x => x.Id)
          .HasDefaultValueSql("NEWID()");

        builder
          .Property(t => t.Name)
          .IsRequired()
          .HasMaxLength(100).IsUnicode(false);

        builder
          .Property(t => t.DisplayName)
          .IsRequired()
          .HasMaxLength(100);

        builder
          .Ignore(t => t.Depth);
    }
}
