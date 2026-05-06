using Rishvi.Modules.EbayScrapeSettings.Models;

namespace Rishvi.Modules.EbayScrapeSettings.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="EbayScrapeSetting"/>.
/// </summary>
public class EbayScrapeSettingConfiguration : Core.Data.IEntityTypeConfiguration<EbayScrapeSetting>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="EbayScrapeSetting"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<EbayScrapeSetting> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.ProductSearchText)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.NoOfRecordsSave)
            .IsRequired();
    }
}
