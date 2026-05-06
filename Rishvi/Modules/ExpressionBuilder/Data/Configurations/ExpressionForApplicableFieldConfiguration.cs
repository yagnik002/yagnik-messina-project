using Rishvi.Modules.ExpressionBuilder.Models;

namespace Rishvi.Modules.ExpressionBuilder.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="ExpressionForApplicableField"/>.
/// </summary>
/// <param name="builder">The builder to be used to configure the entity.</param>
public class ExpressionForApplicableFieldConfiguration : Core.Data.IEntityTypeConfiguration<ExpressionForApplicableField>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ExpressionForApplicableField"/> entity.
    /// </summary>
    public void Map(EntityTypeBuilder<ExpressionForApplicableField> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.Name)
        .IsRequired()
        .HasMaxLength(500);

    }
}
