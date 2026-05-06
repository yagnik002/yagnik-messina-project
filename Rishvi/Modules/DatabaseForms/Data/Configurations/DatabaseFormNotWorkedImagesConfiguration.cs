using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseFormNotWorkingImages"/>.
/// </summary>
public class DatabaseFormNotWorkedImagesConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseFormNotWorkingImages>
{
	/// <summary>
	/// Configures the properties and relationships of the <see cref="DatabaseFormNotWorkingImages"/> entity.
	/// </summary>
	/// <param name="builder">The builder to be used to configure the entity type.</param>
	public void Map(EntityTypeBuilder<DatabaseFormNotWorkingImages> builder)
	{
		builder
			.Property(x => x.Id)
			.HasDefaultValueSql("NEWID()");

		builder
			.Property(t => t.EditedImageLink)
			.IsRequired()
			.HasMaxLength(500);

		builder
			.Property(t => t.ImageLink)
			.IsRequired()
			.HasMaxLength(500);
	}
}
