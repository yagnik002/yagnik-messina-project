namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Entity Type Configuration
/// </summary>
/// <typeparam name="TEntityType"></typeparam>
public interface IEntityTypeConfiguration<TEntityType> where TEntityType : class
{
    void Map(EntityTypeBuilder<TEntityType> builder);
}
