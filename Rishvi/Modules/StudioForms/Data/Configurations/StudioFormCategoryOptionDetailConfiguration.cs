using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="StudioFormCategoryOptionDetail"/> entity.
/// </summary>
public class StudioFormCategoryOptionDetailConfiguration : Core.Data.IEntityTypeConfiguration<StudioFormCategoryOptionDetail>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioFormCategoryOptionDetail"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<StudioFormCategoryOptionDetail> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.CategoryOptionValue)
            .HasMaxLength(500);
    }
}
