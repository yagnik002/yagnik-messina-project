using Rishvi.Modules.Types.Models;

namespace Rishvi.Modules.Types.ListOrders;

/// <summary>
/// Represents a list order for <see cref="ItemType"/> objects.
/// </summary>
public class ItemTypeListOrder : BaseListOrder<ItemType>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItemTypeListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="ItemType"/> objects.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public ItemTypeListOrder(IQueryable<ItemType> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by item name.
    /// </summary>
    internal void ItemName()
    {
        Query = OrderBy(t => t.ItemName);
    }

    /// <summary>
    /// Orders the query by gender's brand name.
    /// </summary>
    internal void Gender()
    {
        Query = OrderBy(t => t.Gender.BrandName);
    }

    /// <summary>
    /// Orders the query by category's brand name.
    /// </summary>
    internal void Category()
    {
        Query = OrderBy(t => t.Category.BrandName);
    }

    /// <summary>
    /// Orders the query by eBay category name.
    /// </summary>
    internal void EbayCategory()
    {
        Query = OrderBy(t => t.EbayCategory.EbayCategoryName);
    }

    /// <summary>
    /// Orders the query by the name of the user who added the item.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date of the item.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
