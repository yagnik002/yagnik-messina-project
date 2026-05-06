using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.LookUps.Models.DTOs;

namespace Rishvi.Modules.LookUps.Filters;

/// <summary>
/// Represents a filter for querying <see cref="LookUp"/> entities based on the specified criteria.
/// </summary>
public class LookUpFilter : BaseFilter<LookUp, LookUpFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LookUpFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="LookUp"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public LookUpFilter(IQueryable<LookUp> query, LookUpFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="LookUp.LookUpMasterId"/> property.
    /// </summary>
    internal void LookUpMasterId()
    {
        Query = Query.Where(w => w.LookUpMasterId == Dto.LookUpMasterId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="LookUp.BrandName"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.BrandName.ToLower().Contains(Dto.Name.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="LookUp.CreatedAt"/> property to include entities created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="LookUp.CreatedAt"/> property to include entities created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="LookUp.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
