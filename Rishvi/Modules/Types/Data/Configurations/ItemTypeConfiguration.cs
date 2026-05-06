using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.Types.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="ItemType"/>.
/// </summary>
public class ItemTypeConfiguration : Core.Data.IEntityTypeConfiguration<ItemType>
{
    public void Map(EntityTypeBuilder<ItemType> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.ItemName)
        .IsRequired()
        .HasMaxLength(500);

    }
}
