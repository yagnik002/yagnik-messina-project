using Rishvi.Modules.AdminRolePermissions.Models;

namespace Rishvi.Modules.AdminRolePermissions.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AdminRole"/>.
/// </summary>
public class AdminRoleConfiguration : Core.Data.IEntityTypeConfiguration<AdminRole>
{
  /// <summary>
  /// Configures the properties and relationships of the <see cref="AdminRole"/> entity.
  /// </summary>
  /// <param name="builder">The builder to be used to configure the entity type.</param>
  public void Map(EntityTypeBuilder<AdminRole> builder)
  {
    builder
      .Property(x => x.Id)
      .HasDefaultValueSql("NEWID()");

    builder
      .Property(t => t.Name)
      .IsRequired()
      .HasMaxLength(50);

    builder
      .Property(t => t.SystemName)
      .IsRequired()
      .HasMaxLength(50);
  }
}
