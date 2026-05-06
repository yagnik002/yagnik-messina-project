using Rishvi.Modules.Sizes.Models;

namespace Rishvi.Modules.Sizes.Data.Configurations;

/// <summary>
/// Configures the properties for the <see cref="Size"/> entity.
/// </summary>
public class SizeConfiguration : Core.Data.IEntityTypeConfiguration<Size>
{
    public void Map(EntityTypeBuilder<Size> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.SizeName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.SizeTitle)
            .IsRequired()
            .HasMaxLength(500);
    }
}
