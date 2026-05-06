namespace Rishvi.Modules.Notes.Data.Configurations;

/// <summary>
/// Configuration class for the Notes entity.
/// </summary>
public class NotesConfiguration : Core.Data.IEntityTypeConfiguration<Rishvi.Modules.Notes.Models.Notes>
{
    /// <summary>
    /// Configures the Notes entity properties.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the Notes entity.</param>
    public void Map(EntityTypeBuilder<Rishvi.Modules.Notes.Models.Notes> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.NoteName)
            .IsRequired()
            .HasMaxLength(500);
    }
}
