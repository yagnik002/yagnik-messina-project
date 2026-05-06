using Rishvi.Modules.CollectItems.Models;

namespace Rishvi.Modules.CollectItems.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="CollectItem"/>.
/// </summary>
public class CollectItemConfiguration : Core.Data.IEntityTypeConfiguration<CollectItem>
{
    private const int StudioNameMaxLength = 500;
    private const int SkuMaxLength = 500;
    private const int ReasonMaxLength = 500;
    private const int BinRackMaxLength = 500;

    /// <summary>
    /// Configures the properties and relationships of the <see cref="CollectItem"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<CollectItem> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(x => x.StudioName)
            .HasMaxLength(StudioNameMaxLength);

        builder
            .Property(x => x.SKU)
            .HasMaxLength(SkuMaxLength);

        builder
            .Property(x => x.Reason)
            .HasMaxLength(ReasonMaxLength);

        builder
            .Property(x => x.BinRack)
            .HasMaxLength(BinRackMaxLength);
    }
}
