using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.Filters;

/// <summary>
/// Represents a filter for querying <see cref="CollectItemListDto"/> entities based on the specified criteria.
/// </summary>
public class CollectItemFilter : BaseFilter<CollectItemListDto, CollectItemFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectItemFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="CollectItemListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public CollectItemFilter(IQueryable<CollectItemListDto> query, CollectItemFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.SKU"/> property.
    /// </summary>
    internal void SKU()
    {
        Query = Query.Where(x => x.SKU.ToLower().Contains(Dto.SKU.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.StudioName"/> property.
    /// </summary>
    internal void StudioName()
    {
        Query = Query.Where(x => x.StudioName.ToLower().Contains(Dto.StudioName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.CreatedAt"/> property for items created after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(x => x.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.CreatedAt"/> property for items created before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(x => x.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(x => x.CreatedById == Dto.CreatedById);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.CollectedById"/> property.
    /// </summary>
    internal void CollectedById()
    {
        Query = Query.Where(x => x.CollectedById == Dto.CollectedById);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.CollectedAt"/> property for items collected after the specified date.
    /// </summary>
    internal void FromCollectedAt()
    {
        Query = Query.Where(x => x.CollectedAt != null && x.CollectedAt.Value.Date >= Dto.FromCollectedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CollectItemListDto.CollectedAt"/> property for items collected before the specified date.
    /// </summary>
    internal void ToCollectedAt()
    {
        Query = Query.Where(x => x.CollectedAt != null && x.CollectedAt.Value.Date <= Dto.ToCollectedAt.Value.Date);
    }
}
