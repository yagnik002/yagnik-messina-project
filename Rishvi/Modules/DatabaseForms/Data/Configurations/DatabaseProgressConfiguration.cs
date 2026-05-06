using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="ProgressBarDetail"/>.
/// </summary>
public class DatabaseProgressConfiguration : Core.Data.IEntityTypeConfiguration<ProgressBarDetail>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ProgressBarDetail"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>

    public void Map(EntityTypeBuilder<ProgressBarDetail> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
