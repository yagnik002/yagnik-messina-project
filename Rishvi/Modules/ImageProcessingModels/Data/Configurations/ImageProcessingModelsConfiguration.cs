using Rishvi.Modules.ImageProcessingModels.Models;

namespace Rishvi.Modules.ImageProcessingModels.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="ImageProcessingModel"/>.
/// </summary>
public class ImageProcessingModelsConfiguration : Core.Data.IEntityTypeConfiguration<ImageProcessingModel>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ImageProcessingModel"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="ImageProcessingModel"/> entity.</param>
    public void Map(EntityTypeBuilder<ImageProcessingModel> builder)
    {
        builder.ToTable("ImageProcessingModels");
        
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);
    }
}
