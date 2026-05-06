using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.Types.Data.Configurations;

/// <summary>
/// Configures the FabricsFitsType entity type.
/// </summary>
public class FabricsFitsTypeConfiguration : Core.Data.IEntityTypeConfiguration<FabricsFitsType>
{
    /// <summary>
    /// Configures the properties and relationships of the FabricsFitsType entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the FabricsFitsType entity.</param>
    public void Map(EntityTypeBuilder<FabricsFitsType> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.FabricsFitsName)
            .IsRequired()
            .HasMaxLength(500);

    }
}
