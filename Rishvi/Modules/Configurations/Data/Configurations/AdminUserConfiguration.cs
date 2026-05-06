using Rishvi.Modules.Configurations.Models;

namespace Rishvi.Modules.Configurations.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="Configuration"/>.
/// </summary>
public class ConfigurationsConfiguration : Core.Data.IEntityTypeConfiguration<Configuration>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="Configuration"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<Configuration> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        //Set unique value
        builder
            .HasIndex(x => x.ConfigurationType, "IX_ConfigurationsUniqueConfigurationType")
            .IsUnique();
    }
}
