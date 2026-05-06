using Rishvi.Modules.Reasons.Models;

namespace Rishvi.Modules.Reasons.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="Reason"/>.
/// </summary>
public class ReasonsConfiguration : Core.Data.IEntityTypeConfiguration<Reason>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="Reason"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="Reason"/> entity.</param>
    public void Map(EntityTypeBuilder<Reason> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.ReasonName)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);
    }
}
