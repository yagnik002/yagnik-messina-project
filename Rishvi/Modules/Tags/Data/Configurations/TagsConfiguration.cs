namespace Rishvi.Modules.Tags.Data.Configurations;

/// <summary>
/// Configuration class for the Tags entity.
/// </summary>
public class TagsConfiguration : Core.Data.IEntityTypeConfiguration<Models.Tags>
{
    /// <summary>
    /// Configures the Tags entity type.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the Tags entity type.</param>
    public void Map(EntityTypeBuilder<Models.Tags> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.TagsName)
            .IsRequired()
            .HasMaxLength(500);

    }
}
