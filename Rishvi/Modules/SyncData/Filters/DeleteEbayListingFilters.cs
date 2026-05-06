using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Filters;

/// <summary>
/// Represents a filter for querying <see cref="DeleteEbayListingDto"/> entities based on the specified criteria.
/// </summary>
public class DeleteEbayListingFilters : BaseFilter<DeleteEbayListingDto, DeleteTemplateRequestDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteEbayListingFilters"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="DeleteEbayListingDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public DeleteEbayListingFilters(IQueryable<DeleteEbayListingDto> query, DeleteTemplateRequestDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="DeleteEbayListingDto.SKU"/> property.
    /// </summary>
    internal void SKU()
    {
        Query = Query.Where(w => w.SKU.ToLower().Contains(Dto.SKU.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="DeleteEbayListingDto.Title"/> property.
    /// </summary>
    internal void Title()
    {
        Query = Query.Where(w => w.Title.ToLower().Contains(Dto.Title.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="DeleteEbayListingDto.DeletedAt"/> property.
    /// </summary>
    internal void DeletedAt()
    {
        Query = Query.Where(w => w.DeletedAt.Value.Date == Dto.DeletedAt.Value.Date);
    }
}
