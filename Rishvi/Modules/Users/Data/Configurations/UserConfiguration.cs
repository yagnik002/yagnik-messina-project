using Rishvi.Modules.Users.Models;

namespace Rishvi.Modules.Users.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="User"/>.
/// </summary>
public class UserMap : Core.Data.IEntityTypeConfiguration<User>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="User"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the <see cref="User"/> entity.</param>
    public void Map(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.UserId);

        builder
            .Property(x => x.Firstname)
            .HasMaxLength(500);

        builder
            .Property(x => x.Lastname)
            .HasMaxLength(500);

        builder
            .Property(x => x.EmailAddress)
            .HasMaxLength(256);

        builder
            .Property(x => x.Username)
            .HasMaxLength(256);

        builder
            .Property(x => x.Company)
            .HasMaxLength(1000);

        builder
            .Property(x => x.LinnworksServerUrl)
            .HasMaxLength(500);
    }
}
