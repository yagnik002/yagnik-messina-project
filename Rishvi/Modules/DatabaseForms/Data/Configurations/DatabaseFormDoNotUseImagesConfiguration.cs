using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseFormDoNotUseImages"/>.
/// </summary>
public class DatabaseFormDoNotUseImagesConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseFormDoNotUseImages>
{
	/// <summary>
	/// Configures the properties and relationships of the <see cref="DatabaseFormDoNotUseImages"/> entity.
	/// </summary>
	/// <param name="builder">The builder to be used to configure the entity type.</param>
	public void Map(EntityTypeBuilder<DatabaseFormDoNotUseImages> builder)
	{
		builder
			.Property(x => x.Id)
			.HasDefaultValueSql("NEWID()");

		builder
			.Property(t => t.ImageLink)
			.IsRequired()
			.HasMaxLength(500);
	}
}
