using Rishvi.Modules.CategoryOptions.Models;

namespace Rishvi.Modules.CategoryOptions.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="CategoryOption"/>.
/// </summary>
public class CategoryOptionConfiguration : Core.Data.IEntityTypeConfiguration<CategoryOption>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="CategoryOption"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<CategoryOption> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.CategoryOptionName)
            .IsRequired()
            .HasMaxLength(500);
    }
}
