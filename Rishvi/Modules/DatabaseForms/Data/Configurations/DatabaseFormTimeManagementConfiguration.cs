using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseFormTimeManagement"/>.
/// </summary>
public class DatabaseFormTimeManagementConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseFormTimeManagement>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="DatabaseFormTimeManagement"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<DatabaseFormTimeManagement> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");
    }
}
