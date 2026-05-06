using Rishvi.Modules.ConditionComments.Models;

namespace Rishvi.Modules.ConditionComments.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="ConditionComment"/>.
/// </summary>
public class ConditionCommentConfiguration : Core.Data.IEntityTypeConfiguration<ConditionComment>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="ConditionComment"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<ConditionComment> builder)
    {
        builder
            .Property(x => x.Id).HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.ConditionCommentName)
            .IsRequired()
            .HasMaxLength(500);
    }
}
