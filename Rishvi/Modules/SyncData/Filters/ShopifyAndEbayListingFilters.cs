using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ShopifyAndEbayListingDto"/> entities based on the specified criteria.
/// </summary>
public class ShopifyAndEbayListingFilters : BaseFilter<ShopifyAndEbayListingDto, ShopifyAndEbayListingFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShopifyAndEbayListingFilters"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ShopifyAndEbayListingDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ShopifyAndEbayListingFilters(IQueryable<ShopifyAndEbayListingDto> query, ShopifyAndEbayListingFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyAndEbayListingDto.SKU"/> property.
    /// </summary>
    internal void SKU()
    {
        Query = Query.Where(w => w.SKU.ToLower().Contains(Dto.SKU.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyAndEbayListingDto.CreatedAt"/> property to include listings created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Value.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ShopifyAndEbayListingDto.CreatedAt"/> property to include listings created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Value.Date <= Dto.ToCreatedAt.Value.Date);
    }
}
