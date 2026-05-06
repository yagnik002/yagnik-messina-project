using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ItemType"/> entities based on the specified criteria.
/// </summary>
public class ItemTypeFilter : BaseFilter<ItemType, ItemTypeFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItemTypeFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ItemType"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ItemTypeFilter(IQueryable<ItemType> query, ItemTypeFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.ItemName"/> property.
    /// </summary>
    internal void ItemName()
    {
        Query = Query.Where(w => w.ItemName.ToLower().Contains(Dto.ItemName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        Query = Query.Where(w => w.CategoryId == Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.Category.BrandName"/> property.
    /// </summary>
    internal void CategoryName()
    {
        Query = Query.Where(w => w.Category.BrandName.ToLower().Contains(Dto.CategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.EbayCategoryId"/> property.
    /// </summary>
    internal void EbayCategoryId()
    {
        Query = Query.Where(w => w.EbayCategoryId == Dto.EbayCategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.CreatedAt"/> property for items created after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.CreatedAt"/> property for items created before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ItemType.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
