using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Filters;

/// <summary>
/// Represents a filter for querying <see cref="BrandLookupPercentage"/> entities based on the specified criteria.
/// </summary>
public class BrandLookupPercentageFilter : BaseFilter<BrandLookupPercentage, BrandLookupPercentageFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BrandLookupPercentageFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="BrandLookupPercentage"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public BrandLookupPercentageFilter(IQueryable<BrandLookupPercentage> query, BrandLookupPercentageFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandLookupPercentage.Brand.BrandName"/> property.
    /// </summary>
    internal void BrandName()
    {
        Query = Query.Where(w => w.Brand.BrandName.ToLower().Contains(Dto.BrandName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandLookupPercentage.BrandId"/> property.
    /// </summary>
    internal void BrandId()
    {
        Query = Query.Where(w => w.BrandId == Dto.BrandId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandLookupPercentage.Percentage"/> property.
    /// </summary>
    internal void Percentage()
    {
        Query = Query.Where(w => w.Percentage == Dto.Percentage);
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandLookupPercentage.CreatedAt"/> property for records created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandLookupPercentage.CreatedAt"/> property for records created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandLookupPercentage.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
