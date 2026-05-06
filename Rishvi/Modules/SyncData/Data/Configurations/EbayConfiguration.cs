using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.SyncData.Data.Configurations;

/// <summary>
/// Represents the configuration settings for the <see cref="EbayListing"/> entity.
/// </summary>
public class EbayConfiguration : Core.Data.IEntityTypeConfiguration<EbayListing>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="EbayListing"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<EbayListing> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
    }
}
