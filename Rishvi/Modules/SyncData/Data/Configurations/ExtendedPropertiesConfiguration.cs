using Rishvi.Modules.SyncData.Models;

namespace Rishvi.Modules.SyncData.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="ExtendedProperties"/> entity type.
/// </summary>
public class ExtendedPropertiesConfiguration : Core.Data.IEntityTypeConfiguration<ExtendedProperties>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ExtendedProperties"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ExtendedProperties> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
        builder.Property(t => t.SKU).HasMaxLength(100);
        builder.Property(t => t.ArmpitToArmpit).HasMaxLength(100);
        builder.Property(t => t.Length).HasMaxLength(100);
        builder.Property(t => t.CollarToHem).HasMaxLength(100);
        builder.Property(t => t.UKShoeSize).HasMaxLength(100);
        builder.Property(t => t.Rise).HasMaxLength(100);
        builder.Property(t => t.UsShoeSize).HasMaxLength(100);
        builder.Property(t => t.SoleLength).HasMaxLength(100);
        builder.Property(t => t.Height).HasMaxLength(100);
        builder.Property(t => t.Width).HasMaxLength(100);
        builder.Property(t => t.ChestSize).HasMaxLength(100);
        builder.Property(t => t.Waist).HasMaxLength(100);
        builder.Property(t => t.ArmpitToCuff).HasMaxLength(100);
        builder.Property(t => t.EUShoeSize).HasMaxLength(100);
        builder.Property(t => t.Circumference).HasMaxLength(100);
        builder.Property(t => t.HeelHight).HasMaxLength(100);
        builder.Property(t => t.Gender).HasMaxLength(100);
        builder.Property(t => t.Size).HasMaxLength(100);
        builder.Property(t => t.EbayCategoryId).HasMaxLength(100);
        builder.Property(x => x.LastUpdated).HasDefaultValueSql("GETUTCDATE()");
    }
}
