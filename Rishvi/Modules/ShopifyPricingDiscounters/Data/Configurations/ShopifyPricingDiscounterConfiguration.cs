using Rishvi.Modules.ShopifyPricingDiscounters.Models;

namespace Rishvi.Modules.ShopifyPricingDiscounters.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="ShopifyPricingDiscounter"/> entity.
/// Implements the <see cref="Core.Data.IEntityTypeConfiguration{ShopifyPricingDiscounter}"/> interface.
/// </summary>
public class ShopifyShopifyPricingDiscounterConfiguration : Core.Data.IEntityTypeConfiguration<ShopifyPricingDiscounter>
{
    /// <summary>
    /// Configures the entity of type <see cref="ShopifyPricingDiscounter"/>.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ShopifyPricingDiscounter> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.ReduceByPercentage)
            .IsRequired();

        builder.Property(t => t.IncreaseByEveryWeeks)
            .IsRequired();

        builder.Property(t => t.BestOfferAcceptPercentage)
            .IsRequired();

    }
}
