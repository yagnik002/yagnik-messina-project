using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseFormImages"/>.
/// </summary>
public class DatabaseFormImagesConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseFormImages>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="DatabaseFormImages"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<DatabaseFormImages> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.ImageName)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.ImageLink)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.IsSKUReference)
            .HasDefaultValue(false);
    }
}
