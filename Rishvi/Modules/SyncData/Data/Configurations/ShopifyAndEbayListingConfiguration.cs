using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.SyncData.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="ShopifyAndEbayListing"/>.
/// </summary>
public class ShopifyAndEbayListingConfiguration : Core.Data.IEntityTypeConfiguration<ShopifyAndEbayListing>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ShopifyAndEbayListing"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ShopifyAndEbayListing> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
    }
}
