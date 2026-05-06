using Rishvi.Modules.ExpressionBuilder.Models;

namespace Rishvi.Modules.ExpressionBuilder.Data.Configurations;

/// <summary>
/// Configures the properties for the <see cref="ExpressionFor"/> entity.
/// </summary>
public class ExpressionForConfiguration : Core.Data.IEntityTypeConfiguration<ExpressionFor>
{
    /// <summary>
    /// Configures the entity of type <see cref="ExpressionFor"/>.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ExpressionFor> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.Name)
        .IsRequired()
        .HasMaxLength(500);

    }
}
