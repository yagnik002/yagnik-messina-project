using Rishvi.Modules.GeneralSetting.Models;

namespace Rishvi.Modules.GeneralSetting.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="GeneralSettings"/> entity.
/// </summary>
public class GeneralSettingConfiguration : Core.Data.IEntityTypeConfiguration<GeneralSettings>
{
    /// <summary>
    /// Configures the properties of the <see cref="GeneralSettings"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<GeneralSettings> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.Key)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(t => t.Value)
        .IsRequired()
        .HasMaxLength(100);
    }
}
