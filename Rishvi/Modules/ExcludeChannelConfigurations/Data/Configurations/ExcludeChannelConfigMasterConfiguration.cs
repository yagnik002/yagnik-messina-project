using Rishvi.Modules.ExcludeChannelConfigurations.Models;

namespace Rishvi.Modules.ExcludeChannelConfigurations.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="ExcludeChannelConfigMaster"/> entity.
/// </summary>
public class ExcludeChannelConfigMasterConfiguration : Core.Data.IEntityTypeConfiguration<ExcludeChannelConfigMaster>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ExcludeChannelConfigMaster"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ExcludeChannelConfigMaster> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
    }
}
