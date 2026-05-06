using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="ImageProcessQueue"/>.
/// </summary>
public class ImageProcessQueueConfiguration : Core.Data.IEntityTypeConfiguration<ImageProcessQueue>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ImageProcessQueue"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<ImageProcessQueue> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.TaskType)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(t => t.TaskStatus)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(t => t.RetryCount)
            .HasDefaultValue(0);

        builder
            .Property(t => t.TaskData)
            .IsRequired()
            .HasMaxLength(-1); // nvarchar(MAX)

        builder
            .Property(t => t.Priority)
            .HasDefaultValue(0);

        builder
            .Property(t => t.ErrorMessage)
            .HasMaxLength(-1); // nvarchar(MAX)

        builder
            .Property(t => t.ApiUrl)
            .HasMaxLength(-1); // nvarchar(MAX)

        builder
            .Property(t => t.Request)
            .HasMaxLength(-1); // nvarchar(MAX)

        builder
            .Property(t => t.Response)
            .HasMaxLength(-1); // nvarchar(MAX)

        builder
            .Property(t => t.CreatedAt)
            .HasDefaultValueSql("GetDate()");

        builder
            .Property(t => t.UpdatedAt)
            .HasDefaultValueSql("GetDate()");
    }
} 
