using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="StudioInUse"/> entity.
/// </summary>
public class StudioInUseConfiguration : Core.Data.IEntityTypeConfiguration<StudioInUse>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioInUse"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<StudioInUse> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
