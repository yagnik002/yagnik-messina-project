using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="StudioFormAssignedUser"/> entity.
/// </summary>
public class StudioFormAssignedUserConfiguration : Core.Data.IEntityTypeConfiguration<StudioFormAssignedUser>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="StudioFormAssignedUser"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<StudioFormAssignedUser> builder)
    {
        builder.Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.AssignedUserId)
            .IsRequired();

        builder
            .Property(t => t.StudioId)
            .IsRequired();

        builder
            .Property(t => t.StudioCreateDate)
            .IsRequired();
    }
}
