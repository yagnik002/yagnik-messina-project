using Rishvi.Modules.Reasons.Models.DTOs;

namespace Rishvi.Modules.Reasons.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ReasonsListDto"/> entities based on the specified criteria.
/// </summary>
public class ReasonsFilter : BaseFilter<ReasonsListDto, ReasonsFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReasonsFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ReasonsListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ReasonsFilter(IQueryable<ReasonsListDto> query, ReasonsFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="ReasonsListDto.Reason"/> property.
    /// </summary>
    internal void Reason()
    {
        Query = Query.Where(w => w.Reason.ToLower().Contains(Dto.Reason.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ReasonsListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
