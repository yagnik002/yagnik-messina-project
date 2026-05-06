using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Filters;

/// <summary>
/// Represents a filter for querying <see cref="PriceSuggestorLog"/> entities based on the specified criteria.
/// </summary>
public class PriceSuggestorLogFilter : BaseFilter<PriceSuggestorLog, PriceSuggestorLogFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PriceSuggestorLogFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="PriceSuggestorLog"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public PriceSuggestorLogFilter(IQueryable<PriceSuggestorLog> query, PriceSuggestorLogFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="PriceSuggestorLog.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.ToLower().Contains(Dto.Name.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="PriceSuggestorLog.Status"/> property.
    /// </summary>
    internal void Status()
    {
        Query = Query.Where(w => w.Status.ToLower().Contains(Dto.Status.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="PriceSuggestorLog.CreatedAt"/> property to include logs created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="PriceSuggestorLog.CreatedAt"/> property to include logs created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }
}
