using Rishvi.Modules.StudioFormKeyboardMappings.Models;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="StudioFormKeyboardMapping"/>.
/// </summary>
public class StudioFormKeyboardMappingConfigurations : Core.Data.IEntityTypeConfiguration<StudioFormKeyboardMapping>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioFormKeyboardMapping"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="StudioFormKeyboardMapping"/> entity.</param>
    public void Map(EntityTypeBuilder<StudioFormKeyboardMapping> builder)
    {
        builder
            .ToTable("StudioFormKeyboardMappings");
        
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.KeyCombination)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);
    }
}
