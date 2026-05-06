namespace Rishvi.Modules.AdminUsers.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AdminUser"/>.
/// </summary>
public class AdminUsersConfiguration : Core.Data.IEntityTypeConfiguration<AdminUser>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="AdminUser"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<AdminUser> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(250).IsUnicode(false);

        builder
            .Property(t => t.Email)
            .IsRequired()
            .HasMaxLength(256).IsUnicode(false);

        builder
            .Property(t => t.Password)
            .IsRequired()
            .HasMaxLength(256).IsUnicode(false);

        builder
            .Property(t => t.Salt)
            .IsRequired()
            .HasMaxLength(128).IsUnicode(false);

        builder
            .Property(t => t.ForgotPasswordToken)
            .HasMaxLength(256).IsUnicode(false);
    }
}
