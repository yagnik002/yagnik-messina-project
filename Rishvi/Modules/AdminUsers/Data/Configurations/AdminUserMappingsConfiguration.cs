namespace Rishvi.Modules.AdminUsers.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AdminUserMappings"/>.
/// </summary>
public class AdminUserMappingsConfiguration : Core.Data.IEntityTypeConfiguration<AdminUserMappings>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="AdminUserMappings"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<AdminUserMappings> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
