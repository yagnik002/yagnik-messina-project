using Rishvi.Modules.EbayCategories.Models;

namespace Rishvi.Modules.EbayCategories.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="EbayCategory"/>.
/// </summary>
public class EbayCategoryConfiguration : Core.Data.IEntityTypeConfiguration<EbayCategory>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="EbayCategory"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<EbayCategory> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.EbayCategoryName)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.EbayCategoryCode)
            .IsRequired()
            .HasMaxLength(500);
    }
}
