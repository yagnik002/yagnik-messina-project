using Rishvi.Modules.SyncData.Models;

namespace Rishvi.Modules.SyncData.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="EbayTemplates"/>.
/// </summary>
public class EbayTemplatesConfiguration : Core.Data.IEntityTypeConfiguration<EbayTemplates>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="EbayTemplates"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity.</param>
    public void Map(EntityTypeBuilder<EbayTemplates> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
        builder.Property(t => t.TemplateId).HasMaxLength(100);
        builder.Property(t => t.InventoryItemId).HasMaxLength(100);
        builder.Property(t => t.ConfigId).HasMaxLength(100);
        builder.Property(t => t.ConfigName).HasMaxLength(100);
        builder.Property(t => t.ListingIds).HasMaxLength(1000);
        builder.Property(t => t.SKU).HasMaxLength(100);
        builder.Property(t => t.StartTime).HasMaxLength(100);
        builder.Property(t => t.AccountId).HasMaxLength(100);
        builder.Property(t => t.Barcode).HasMaxLength(1000);
        builder.Property(t => t.Title).HasMaxLength(1000);
        builder.Property(t => t.Status).HasMaxLength(100);
        builder.Property(t => t.ePID).HasMaxLength(100);
        builder.Property(t => t.ErrorMessage).HasMaxLength(1000);
        builder.Property(t => t.IsRelist).HasDefaultValue(false);
        builder.Property(t => t.EndListStatus).HasMaxLength(100);
        builder.Property(t => t.ReListStatus).HasMaxLength(100);
    }
}
