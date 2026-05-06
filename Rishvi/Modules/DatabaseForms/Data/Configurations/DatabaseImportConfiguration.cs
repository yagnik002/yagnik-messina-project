using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="ImportConfiguration"/>.
/// </summary>
public class DatabaseImportConfiguration : Core.Data.IEntityTypeConfiguration<ImportConfiguration>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ImportConfiguration"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<ImportConfiguration> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
