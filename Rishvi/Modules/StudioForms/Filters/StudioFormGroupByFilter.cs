using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Filters;

/// <summary>
/// Represents a filter for querying <see cref="StudioFormGroupByListDto"/> entities based on the specified criteria.
/// </summary>
public class StudioFormGroupByFilter : BaseFilter<StudioFormGroupByListDto, StudioFormGroupByFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormGroupByFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="StudioFormGroupByListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public StudioFormGroupByFilter(IQueryable<StudioFormGroupByListDto> query, StudioFormGroupByFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormGroupByListDto.StudioId"/> property.
    /// </summary>
    internal void StudioId()
    {
        Query = Query.Where(w => w.StudioId == Dto.StudioId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormGroupByListDto.UserId"/> property.
    /// </summary>
    internal void UserId()
    {
        Query = Query.Where(w => w.UserId == Dto.UserId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormGroupByListDto.CreatedAt"/> property to include records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormGroupByListDto.CreatedAt"/> property to include records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }
}
