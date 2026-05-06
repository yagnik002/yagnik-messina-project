using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.Types.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="FeaturesType"/>.
/// </summary>
public class FeaturesTypeConfiguration : Core.Data.IEntityTypeConfiguration<FeaturesType>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="FeaturesType"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<FeaturesType> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.FeatureName)
            .IsRequired()
            .HasMaxLength(500);

    }
}
