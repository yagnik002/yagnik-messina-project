using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="StudioManagementTime"/> entity.
/// </summary>
public class StudioManagementTimeConfiguration : Core.Data.IEntityTypeConfiguration<StudioManagementTime>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioManagementTime"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<StudioManagementTime> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
