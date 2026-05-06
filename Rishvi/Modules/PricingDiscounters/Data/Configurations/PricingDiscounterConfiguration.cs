using Rishvi.Modules.PricingDiscounters.Models;

namespace Rishvi.Modules.PricingDiscounters.Data.Configurations;

/// <summary>
/// Configures the properties for the <see cref="PricingDiscounter"/> entity.
/// </summary>
public class PricingDiscounterConfiguration : Core.Data.IEntityTypeConfiguration<PricingDiscounter>
{
    public void Map(EntityTypeBuilder<PricingDiscounter> builder)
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
