using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.Types.ListOrders;

/// <summary>
/// Represents a list order for FabricsFitsType entities.
/// </summary>
public class FabricsFitsTypeListOrder : BaseListOrder<FabricsFitsType>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FabricsFitsTypeListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of FabricsFitsType entities.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public FabricsFitsTypeListOrder(IQueryable<FabricsFitsType> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by FabricsFitsName.
    /// </summary>
    internal void FabricsFitsName()
    {
        Query = OrderBy(t => t.FabricsFitsName);
    }

    /// <summary>
    /// Orders the query by Gender's BrandName.
    /// </summary>
    internal void Gender()
    {
        Query = OrderBy(t => t.Gender.BrandName);
    }

    /// <summary>
    /// Orders the query by Category's BrandName.
    /// </summary>
    internal void Category()
    {
        Query = OrderBy(t => t.Category.BrandName);
    }

    /// <summary>
    /// Orders the query by EbayCategory's EbayCategoryName.
    /// </summary>
    internal void EbayCategory()
    {
        Query = OrderBy(t => t.EbayCategory.EbayCategoryName);
    }

    /// <summary>
    /// Orders the query by the name of the user who added the entity.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date of the entity.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
