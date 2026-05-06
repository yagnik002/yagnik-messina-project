using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.LookUps.Data.Configurations;

/// <summary>
/// Represents the configuration for the LookUp entity type.
/// </summary>
public class LookUpConfiguration : Core.Data.IEntityTypeConfiguration<LookUp>
{
    /// <summary>
    /// Configures the LookUp entity type.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the LookUp entity type.</param>
    public void Map(EntityTypeBuilder<LookUp> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.BrandName)
            .IsRequired()
            .HasMaxLength(500);
    }
}
