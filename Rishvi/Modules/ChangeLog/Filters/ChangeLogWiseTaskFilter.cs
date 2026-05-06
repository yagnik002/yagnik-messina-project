using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.ChangeLog.Models.DTO;

namespace Rishvi.Modules.ChangeLog.Filters;

/// <summary>
/// Represents a filter for querying <see cref="ChangeLogWiseTask"/> entities based on the specified criteria.
/// </summary>
public class ChangeLogWiseTaskFilter : BaseFilter<ChangeLogWiseTask, ChangeLogWiseTaskFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogWiseTaskFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="ChangeLogWiseTask"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public ChangeLogWiseTaskFilter(IQueryable<ChangeLogWiseTask> query, ChangeLogWiseTaskFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogWiseTask.TaskId"/> property.
    /// </summary>
    internal void TaskId()
    {
        Query = Query.Where(w => w.TaskId == Dto.TaskId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogWiseTask.ChangeLogId"/> property.
    /// </summary>
    internal void ChangeLogId()
    {
        Query = Query.Where(w => w.ChangeLogId == Dto.ChangeLogId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogWiseTask.ChangeLogWiseTaskDescription"/> property.
    /// </summary>
    internal void ChangeLogWiseTaskDescription()
    {
        Query = Query.Where(w => w.ChangeLogWiseTaskDescription.ToLower().Contains(Dto.ChangeLogWiseTaskDescription.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogWiseTask.CreatedAt"/> property for records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogWiseTask.CreatedAt"/> property for records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="ChangeLogWiseTask.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
