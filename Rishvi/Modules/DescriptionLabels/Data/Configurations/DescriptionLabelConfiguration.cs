using Rishvi.Modules.DescriptionLabels.Models;

namespace Rishvi.Modules.DescriptionLabels.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DescriptionLabel"/>.
/// </summary>
public class DescriptionLabelConfiguration : Core.Data.IEntityTypeConfiguration<DescriptionLabel>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="DescriptionLabel"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<DescriptionLabel> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.DescriptionLabelName)
            .IsRequired()
            .HasMaxLength(500);
    }
}
