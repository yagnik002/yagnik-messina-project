using Rishvi.Modules.ErrorLogs.Models;

namespace Rishvi.Modules.ErrorLogs.Data.Configurations;

/// <summary>
/// Configures the SystemLog entity type.
/// </summary>
public class SystemLogMap : Core.Data.IEntityTypeConfiguration<SystemLog>
{
    public void Map(EntityTypeBuilder<SystemLog> builder)
    {
        builder
            .HasKey(x => x.SystemLogID);

        builder
            .Property(x => x.ModuleName)
            .HasMaxLength(100);

        builder
            .Property(x => x.RequestHeader)
            .HasMaxLength(1000);

        builder
            .Property(x => x.RequestJson)
            .HasMaxLength(1000);

        builder
            .Property(x => x.ResponseJson)
            .HasMaxLength(1000);

        builder
            .Property(x => x.Status)
            .HasMaxLength(100);

        builder
            .Property(x => x.Message)
            .HasMaxLength(1000);
    }
}
