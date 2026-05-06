using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.ChangeLog.Models.DTO;

namespace Rishvi.Modules.ChangeLog.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ChangeLogs"/> entities based on the specified criteria.
/// </summary>
public class ChangeLogFilter : BaseFilter<ChangeLogs, ChangeLogFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ChangeLogs"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ChangeLogFilter(IQueryable<ChangeLogs> query, ChangeLogFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogs.VersionId"/> property.
    /// </summary>
    internal void VersionId()
    {
        Query = Query.Where(w => w.VersionId == Dto.VersionId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogs.ChangeLogDescription"/> property.
    /// </summary>
    internal void ChangeLogDescription()
    {
        Query = Query.Where(w => w.ChangeLogDescription.ToLower().Contains(Dto.ChangeLogDescription.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogs.CreatedAt"/> property for entries created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogs.CreatedAt"/> property for entries created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogs.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
