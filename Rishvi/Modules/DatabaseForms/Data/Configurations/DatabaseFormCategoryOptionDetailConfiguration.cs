using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseFormCategoryOptionDetail"/>.
/// </summary>
public class DatabaseFormCategoryOptionDetailConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseFormCategoryOptionDetail>
{
	/// <summary>
	/// Configures the properties and relationships of the <see cref="DatabaseFormCategoryOptionDetail"/> entity.
	/// </summary>
	/// <param name="builder">The builder to be used to configure the entity type.</param>
	public void Map(EntityTypeBuilder<DatabaseFormCategoryOptionDetail> builder)
	{
		builder
			.Property(x => x.Id)
			.HasDefaultValueSql("NEWID()");

		builder
			.Property(t => t.CategoryOptionValue)
			.HasMaxLength(1000);
	}
}
