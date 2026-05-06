namespace Rishvi.Modules.Tiktok.Data.Configurations;

/// <summary>
/// Represents the entity type configuration for the <see cref="Rishvi.Modules.Tiktok.Models.TiktokCategory"/> entity.
/// </summary>
public class TiktokConfiguration : Core.Data.IEntityTypeConfiguration<Rishvi.Modules.Tiktok.Models.TiktokCategory>
{
    /// <summary>
    /// Configures the entity of type <see cref="Rishvi.Modules.Tiktok.Models.TiktokCategory"/>.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<Rishvi.Modules.Tiktok.Models.TiktokCategory> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Property(t => t.CategoryName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.CategoryCode)
            .IsRequired()
            .HasMaxLength(500);

    }
}
