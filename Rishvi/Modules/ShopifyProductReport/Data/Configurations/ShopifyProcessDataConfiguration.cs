namespace Rishvi.Modules.ShopifyProductReport.Data.Configurations;

/// <summary>
/// Configuration class for the ShopifyProcessData entity.
/// </summary>
public class ShopifyProcessDataConfiguration : Core.Data.IEntityTypeConfiguration<Models.ShopifyProcessData>
{
    /// <summary>
    /// Configures the ShopifyProcessData entity type.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the ShopifyProcessData entity type.</param>
    public void Map(EntityTypeBuilder<Models.ShopifyProcessData> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.ProcessDataFilePath)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.ProcessType)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.TotalProcessedRecords)
            .IsRequired();

        builder.Property(t => t.StartDate)
            .IsRequired();

        builder.Property(t => t.EndDate)
            .IsRequired();

        builder.Property(t => t.ShopifyProcessQueueId)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.UpdatedAt)
            .HasDefaultValueSql("GETDATE()");

        // Configure foreign key relationship
        builder.HasOne(t => t.ShopifyProcessQueue)
            .WithMany()
            .HasForeignKey(t => t.ShopifyProcessQueueId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
