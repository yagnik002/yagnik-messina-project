using Rishvi.Modules.ErrorLogs.Models.DTOs;

namespace Rishvi.Modules.ErrorLogs.Filters;

/// <summary>
/// Represents a filter for querying <see cref="SystemLogListDto"/> entities based on the specified criteria.
/// </summary>
public class SystemLogFilter : BaseFilter<SystemLogListDto, SystemLogFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SystemLogFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="SystemLogListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public SystemLogFilter(IQueryable<SystemLogListDto> query, SystemLogFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="SystemLogListDto.ModuleName"/> property.
    /// </summary>
    internal void ModuleName()
    {
        Query = Query.Where(w => w.ModuleName.Contains(Dto.ModuleName));
    }

    /// <summary>
    /// Filters the query based on the <see cref="SystemLogListDto.IsError"/> property.
    /// </summary>
    internal void IsError()
    {
        Query = Query.Where(w => w.IsError == Dto.IsError);
    }

    /// <summary>
    /// Filters the query based on the <see cref="SystemLogListDto.Status"/> property.
    /// </summary>
    internal void Status()
    {
        Query = Query.Where(w => w.Status.Equals(Dto.Status));
    }

    /// <summary>
    /// Filters the query based on the <see cref="SystemLogListDto.CreatedAt"/> property for records created after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt >= Dto.FromCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="SystemLogListDto.CreatedAt"/> property for records created before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt <= Dto.ToCreatedAt);
    }
}
