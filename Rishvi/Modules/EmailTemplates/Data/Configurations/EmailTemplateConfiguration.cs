using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="EmailTemplate"/>.
/// </summary>
public class EmailTemplateConfiguration : Core.Data.IEntityTypeConfiguration<EmailTemplate>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="EmailTemplate"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<EmailTemplate> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(t => t.EmailTemplateType)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(t => t.FromName)
            .HasMaxLength(100);

        builder
            .Property(t => t.FromEmail)
            .HasMaxLength(256);

        builder.Ignore(t => t.ToEmails);

        builder
            .Property(t => t._toEmails)
            .HasColumnName("ToEmails");

        builder.Ignore(t => t.BccEmails);

        builder
            .Property(t => t._bccEmails)
            .HasColumnName("BccEmails");

        builder.Ignore(t => t.CcEmails);

        builder
            .Property(t => t._ccEmails)
            .HasColumnName("CcEmails");

        builder
            .Property(t => t.Subject)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(t => t.Content)
            .IsRequired();
    }
}
