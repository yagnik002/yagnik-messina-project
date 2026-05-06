using Rishvi.Modules.ReleaseNotes.Models;

namespace Rishvi.Modules.ReleaseNotes.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="ReleaseNote"/>.
/// </summary>
public class ReleaseNoteConfiguration : Core.Data.IEntityTypeConfiguration<ReleaseNote>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ReleaseNote"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="ReleaseNote"/> entity.</param>
    public void Map(EntityTypeBuilder<ReleaseNote> builder)
    {
        builder.ToTable("ReleaseNotes");

        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.IsActive)
            .HasDefaultValue(true);
    }
}
