using Rishvi.Modules.ImageProcessingSettings.Models;

namespace Rishvi.Modules.ImageProcessingSettings.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="ImageProcessingSetting"/>.
/// </summary>
public class ImageProcessingSettingsConfiguration : Core.Data.IEntityTypeConfiguration<ImageProcessingSetting>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ImageProcessingSetting"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="ImageProcessingSetting"/> entity.</param>
    public void Map(EntityTypeBuilder<ImageProcessingSetting> builder)
    {
        builder.ToTable("ImageProcessingSettings");
        
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);

        builder
            .Property(x => x.ImageType)
            .HasConversion<string>();

        builder
            .Property(x => x.OperationType)
            .HasConversion<string>();
        
        builder
            .Property(x => x.SourceImageType)
            .HasConversion<string>();
    }
}
