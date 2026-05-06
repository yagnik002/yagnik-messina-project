using Rishvi.Modules.SyncData.Models;

namespace Rishvi.Modules.SyncData.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="EbayPriceUpdate"/>.
/// </summary>
public class EbayPriceUpdateConfiguration : Core.Data.IEntityTypeConfiguration<EbayPriceUpdate>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="EbayPriceUpdate"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<EbayPriceUpdate> builder)
    {
        builder.ToTable("EbayPriceUpdate");
        
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.EbayItemId)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(t => t.Price)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(t => t.CreatedAt)
            .HasDefaultValueSql("GetDate()");
    }
} 