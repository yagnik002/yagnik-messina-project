using Rishvi.Modules.ErrorLogs.Models;

namespace Rishvi.Modules.ErrorLogs.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="ErrorLog"/>.
/// </summary>
public class ErrorLogMap : Core.Data.IEntityTypeConfiguration<ErrorLog>
{
    public void Map(EntityTypeBuilder<ErrorLog> builder)
    {
        builder
            .HasKey(x => x.ErrorLogID);

        builder
            .Property(x => x.Name)
            .HasMaxLength(1000);

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);
    }
}
