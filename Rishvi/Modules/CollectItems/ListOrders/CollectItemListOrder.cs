using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.ListOrders;

/// <summary>
/// Represents a list order for CollectItemListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order CollectItemListDto entities.
/// </remarks>
public class CollectItemListOrder : BaseListOrder<CollectItemListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectItemListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of CollectItemListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public CollectItemListOrder(IQueryable<CollectItemListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the SKU property of CollectItemListDto.
    /// </summary>
    internal void SKU()
    {
        Query = OrderBy(t => t.SKU);
    }

    /// <summary>
    /// Orders the query by the StudioName property of CollectItemListDto.
    /// </summary>
    internal void StudioName()
    {
        Query = OrderBy(t => t.StudioName);
    }

    /// <summary>
    /// Orders the query by the IsCollected property of CollectItemListDto.
    /// </summary>
    internal void IsCollected()
    {
        Query = OrderBy(t => t.IsCollected);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of CollectItemListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
