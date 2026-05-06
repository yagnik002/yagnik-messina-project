using Rishvi.Modules.Devices.Models;

namespace Rishvi.Modules.Devices.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="Device"/>.
/// </summary>
public class DevicesConfiguration : Core.Data.IEntityTypeConfiguration<Device>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="Device"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="Device"/> entity.</param>
    public void Map(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Devices");
        
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.DeviceId)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);
    }
}
