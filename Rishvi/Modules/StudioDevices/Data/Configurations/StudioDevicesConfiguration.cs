using Rishvi.Modules.Reasons.Models;
using Rishvi.Modules.StudioDevices.Models;

namespace Rishvi.Modules.StudioDevices.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="Reason"/>.
/// </summary>
public class StudioDevicesConfiguration : Core.Data.IEntityTypeConfiguration<StudioDevice>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioDevice"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="StudioDevice"/> entity.</param>
    public void Map(EntityTypeBuilder<StudioDevice> builder)
    {
        builder.ToTable("StudioDevices");
        
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);
    }
}
