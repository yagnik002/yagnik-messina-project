namespace Rishvi.Modules.TiktokConfiguration.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="Rishvi.Modules.TiktokConfiguration.Models.TiktokConfiguration"/>.
/// </summary>
public class TiktokConfigurationConfiguration : Core.Data.IEntityTypeConfiguration<Rishvi.Modules.TiktokConfiguration.Models.TiktokConfiguration>
{
    /// <summary>
    /// Configures the properties of the <see cref="Rishvi.Modules.TiktokConfiguration.Models.TiktokConfiguration"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity.</param>
    public void Map(EntityTypeBuilder<Rishvi.Modules.TiktokConfiguration.Models.TiktokConfiguration> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.Pricing)
            .IsRequired();

        builder.Property(t => t.NoOfTtemplateCreation)
            .IsRequired();

        builder
            .Property(t => t.ChannelTitleAdjustmentPrefix)
            .HasMaxLength(500);

        builder
            .Property(t => t.ChannelTitleAdjustmentSuffix)
            .HasMaxLength(500);

        builder
            .Property(t => t.TitleExclusionList)
            .HasMaxLength(2000);

        builder
            .Property(t => t.SKUExclusionList)
            .HasMaxLength(2000);

    }
}
