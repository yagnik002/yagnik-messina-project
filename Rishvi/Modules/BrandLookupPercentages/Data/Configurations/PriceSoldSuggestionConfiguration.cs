using Rishvi.Modules.BrandLookupPercentages.Models;

namespace Rishvi.Modules.BrandLookupPercentages.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="PriceSoldSuggestion"/>.
/// </summary>
public class PriceSoldSuggestionConfiguration : Core.Data.IEntityTypeConfiguration<PriceSoldSuggestion>
{
	/// <summary>
	/// Configures the properties and relationships of the <see cref="PriceSoldSuggestion"/> entity.
	/// </summary>
	/// <param name="builder">The builder to be used to configure the entity type.</param>
	public void Map(EntityTypeBuilder<PriceSoldSuggestion> builder)
	{
		builder
			.Property(x => x.Id)
			.HasDefaultValueSql("NEWID()");
	}
}
