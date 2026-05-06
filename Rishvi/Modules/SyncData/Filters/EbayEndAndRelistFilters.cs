using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Filters;

/// <summary>
/// Represents a filter for querying <see cref="EbayEndAndRelistDto"/> entities based on the specified criteria.
/// </summary>
public class EbayEndAndRelistFilters : BaseFilter<EbayEndAndRelistDto, EbayEndAndRelistRequestDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayEndAndRelistFilters"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="EbayEndAndRelistDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public EbayEndAndRelistFilters(IQueryable<EbayEndAndRelistDto> query, EbayEndAndRelistRequestDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="EbayEndAndRelistDto.SKU"/> property.
    /// </summary>
    internal void SKU()
    {
        Query = Query.Where(w => w.SKU.ToLower().Contains(Dto.SKU.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayEndAndRelistDto.Title"/> property.
    /// </summary>
    internal void Title()
    {
        Query = Query.Where(w => w.Title.ToLower().Contains(Dto.Title.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayEndAndRelistDto.ReListAt"/> property.
    /// </summary>
    internal void ReListAt()
    {
        Query = Query.Where(w => w.ReListAt.Value.Date == Dto.ReListAt.Value.Date);
    }
}
