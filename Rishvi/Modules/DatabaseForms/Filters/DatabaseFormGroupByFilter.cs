using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.Filters;

/// <summary>
/// Represents a filter for querying <see cref="DatabaseFormGroupByListDto"/> entities based on the specified criteria.
/// </summary>
public class DatabaseFormGroupByFilter : BaseFilter<DatabaseFormGroupByListDto, DatabaseFormGroupByFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseFormGroupByFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="DatabaseFormGroupByListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public DatabaseFormGroupByFilter(IQueryable<DatabaseFormGroupByListDto> query, DatabaseFormGroupByFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseFormGroupByListDto.StudioId"/> property.
    /// </summary>
    internal void StudioId()
    {
        Query = Query.Where(w => w.StudioId == Dto.StudioId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseFormGroupByListDto.UserId"/> property.
    /// </summary>
    internal void UserId()
    {
        Query = Query.Where(w => w.UserId == Dto.UserId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseFormGroupByListDto.CreatedAt"/> property to include records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseFormGroupByListDto.CreatedAt"/> property to include records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }
}
