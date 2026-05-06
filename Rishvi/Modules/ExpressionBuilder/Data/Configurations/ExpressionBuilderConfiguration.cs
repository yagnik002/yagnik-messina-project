namespace Rishvi.Modules.ExpressionBuilder.Data.Configurations;

/// <summary>
/// Configures the entity of type <see cref="Models.ExpressionBuilder"/>.
/// </summary>
public class ExpressionBuilderConfiguration : Core.Data.IEntityTypeConfiguration<Models.ExpressionBuilder>
{
    /// <summary>
    /// Configures the properties of the <see cref="Models.ExpressionBuilder"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<Models.ExpressionBuilder> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder.Property(t => t.ExpressionValue)
        .IsRequired()
        .HasMaxLength(500);

        builder.Property(t => t.ExpressionResult)
        .IsRequired()
        .HasMaxLength(500);

    }
}
