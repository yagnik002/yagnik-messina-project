using Rishvi.Modules.BrandLookupPercentages.Models;

namespace Rishvi.Modules.BrandLookupPercentages.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="BrandLookupPercentage"/>.
/// </summary>
public class BrandLookupPercentageConfiguration : Core.Data.IEntityTypeConfiguration<BrandLookupPercentage>
{
	/// <summary>
	/// Configures the properties and relationships of the <see cref="BrandLookupPercentage"/> entity.
	/// </summary>
	/// <param name="builder">The builder to be used to configure the entity type.</param>
	public void Map(EntityTypeBuilder<BrandLookupPercentage> builder)
	{
		builder
			.Property(x => x.Id)
			.HasDefaultValueSql("NEWID()");
	}
}
