using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseFormReviewTimeManagement"/>.
/// </summary>
public class DatabaseFormReviewTimeManagementConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseFormReviewTimeManagement>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="DatabaseFormReviewTimeManagement"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<DatabaseFormReviewTimeManagement> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
