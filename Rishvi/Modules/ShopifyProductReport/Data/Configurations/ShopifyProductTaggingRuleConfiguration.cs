namespace Rishvi.Modules.ShopifyProductReport.Data.Configurations;

/// <summary>
/// Configuration class for the ShopifyProductTaggingRule entity.
/// </summary>
public class ShopifyProductTaggingRuleConfiguration : Core.Data.IEntityTypeConfiguration<Models.ShopifyProductTaggingRule>
{
    /// <summary>
    /// Configures the ShopifyProductTaggingRule entity type.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the ShopifyProductTaggingRule entity type.</param>
    public void Map(EntityTypeBuilder<Models.ShopifyProductTaggingRule> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.RuleName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.TagName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Rule)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(t => t.CreatedById)
            .IsRequired();

        builder.Property(t => t.ModifiedById)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.UpdatedAt)
            .HasDefaultValueSql("GETDATE()");

        // Relationships
        builder.HasOne(t => t.CreatedBy)
            .WithMany()
            .HasForeignKey(t => t.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ModifiedBy)
            .WithMany()
            .HasForeignKey(t => t.ModifiedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
} 