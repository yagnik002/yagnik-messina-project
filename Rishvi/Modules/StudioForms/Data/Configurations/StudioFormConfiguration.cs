using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="StudioForm"/> entity.
/// </summary>
public class StudioFormConfiguration : Core.Data.IEntityTypeConfiguration<StudioForm>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioForm"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<StudioForm> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Property(t => t.SKU)
            .HasMaxLength(500);

        builder.Property(t => t.ConsignmentId)
            .HasMaxLength(500);

        builder.Property(t => t.UPC)
            .HasMaxLength(500);

        builder.Property(t => t.ConditionComment)
           .HasMaxLength(5000);

        builder.Property(t => t.Notes)
            .HasMaxLength(5000);

        builder.Property(t => t.IsDelete)
            .HasDefaultValue(false);

        builder.Property(t => t.IsBackgroundRemoveImageProcessed)
            .HasDefaultValue(false);

    }
}
