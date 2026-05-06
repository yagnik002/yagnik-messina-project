using Rishvi.Modules.SyncData.Models;

namespace Rishvi.Modules.SyncData.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="ArchivedProducts"/> entity.
/// </summary>
public class ArchivedProductsConfiguration : Core.Data.IEntityTypeConfiguration<ArchivedProducts>
{
    /// <summary>
    /// Configures the properties of the <see cref="ArchivedProducts"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ArchivedProducts> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
        builder.Property(t => t.StockItemId).HasMaxLength(100);
        builder.Property(t => t.ItemTitle).HasMaxLength(500);
        builder.Property(t => t.ItemNumber).HasMaxLength(100);
        builder.Property(t => t.IsSynced).HasDefaultValue(false);
    }
}
