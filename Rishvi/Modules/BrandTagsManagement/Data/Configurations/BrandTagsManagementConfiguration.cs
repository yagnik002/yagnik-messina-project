namespace Rishvi.Modules.BrandTagsManagement.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="Models.BrandTags"/>.
/// </summary>
public class BrandTagsManagementConfiguration : Core.Data.IEntityTypeConfiguration<Models.BrandTags>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="Models.BrandTags"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<Models.BrandTags> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
