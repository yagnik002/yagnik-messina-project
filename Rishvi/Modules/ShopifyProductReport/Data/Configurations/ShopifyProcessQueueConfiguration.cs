namespace Rishvi.Modules.ShopifyProductReport.Data.Configurations;

/// <summary>
/// Configuration class for the ShopifyProcessQueue entity.
/// </summary>
public class ShopifyProcessQueueConfiguration : Core.Data.IEntityTypeConfiguration<Models.ShopifyProcessQueue>
{
    /// <summary>
    /// Configures the ShopifyProcessQueue entity type.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the ShopifyProcessQueue entity type.</param>
    public void Map(EntityTypeBuilder<Models.ShopifyProcessQueue> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.TaskType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.TaskStatus)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Priority)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.RetryCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.TaskData)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.ErrorMessage)
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.UpdatedAt)
            .HasDefaultValueSql("GETDATE()");
    }
} 