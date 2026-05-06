using Rishvi.Modules.ExpressionBuilder.Models;

namespace Rishvi.Modules.ExpressionBuilder.Data.Configurations;

/// <summary>
/// Configuration class for the <see cref="ExpressionBuilderTran"/> entity.
/// </summary>
public class ExpressionBuilderTranConfiguration : Core.Data.IEntityTypeConfiguration<ExpressionBuilderTran>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ExpressionBuilderTran"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Map(EntityTypeBuilder<ExpressionBuilderTran> builder)
    {
        builder.Property(x => x.Id).HasDefaultValueSql("NEWID()");
    }
}
