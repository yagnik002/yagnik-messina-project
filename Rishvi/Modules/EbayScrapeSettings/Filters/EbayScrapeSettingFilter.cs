using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

namespace Rishvi.Modules.EbayScrapeSettings.Filters;

/// <summary>
/// Represents a filter for querying <see cref="EbayScrapeSettingListDto"/> entities based on the specified criteria.
/// </summary>
public class EbayScrapeSettingFilter : BaseFilter<EbayScrapeSettingListDto, EbayScrapeSettingFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbayScrapeSettingFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="EbayScrapeSettingListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public EbayScrapeSettingFilter(IQueryable<EbayScrapeSettingListDto> query, EbayScrapeSettingFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="EbayScrapeSettingListDto.ProductSearchText"/> property.
    /// </summary>
    internal void ProductSearchText()
    {
        Query = Query.Where(w => w.ProductSearchText.ToLower().Contains(Dto.ProductSearchText.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayScrapeSettingListDto.NoOfRecordsSave"/> property.
    /// </summary>
    internal void NoOfRecordsSave()
    {
        Query = Query.Where(w => w.NoOfRecordsSave == Dto.NoOfRecordsSave);
    }

    /// <summary>
    /// Filters the query based on the <see cref="EbayScrapeSettingListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
