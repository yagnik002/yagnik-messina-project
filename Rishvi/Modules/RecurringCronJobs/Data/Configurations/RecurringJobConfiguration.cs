using Rishvi.Modules.RecurringCronJobs.Models;

namespace Rishvi.Modules.RecurringCronJobs.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="RecurringCronJob"/>.
/// </summary>
public class RecurringJobConfiguration : Core.Data.IEntityTypeConfiguration<RecurringCronJob>
{
    /// <summary>
    /// Configures the properties of the <see cref="RecurringCronJob"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<RecurringCronJob> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.RecurringCronJobTitle)
            .IsRequired()
            .HasMaxLength(1000);

        builder
            .Property(t => t.HangfireId)
            .IsRequired()
            .HasMaxLength(1000);

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(false);
        
        builder
            .Property(t => t.Description)
            .IsRequired(false)
            .HasMaxLength(2000);
    }
}
