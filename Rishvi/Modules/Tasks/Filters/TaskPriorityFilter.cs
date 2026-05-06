using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;

namespace Rishvi.Modules.Tasks.Filters;

/// <summary>
/// Represents a filter for querying <see cref="TaskPriority"/> entities based on the specified criteria.
/// </summary>
public class TaskPriorityFilter : BaseFilter<TaskPriority, TaskPriorityFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskPriorityFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="TaskPriority"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public TaskPriorityFilter(IQueryable<TaskPriority> query, TaskPriorityFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="TaskPriority.TaskPriorityName"/> property.
    /// </summary>
    internal void TaskPriorityName()
    {
        Query = Query.Where(w => w.TaskPriorityName.ToLower().Contains(Dto.TaskPriorityName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskPriority.TaskPriorityIcon"/> property.
    /// </summary>
    internal void TaskPriorityIcon()
    {
        Query = Query.Where(w => w.TaskPriorityIcon.ToLower().Contains(Dto.TaskPriorityIcon.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskPriority.TaskPriorityCssClass"/> property.
    /// </summary>
    internal void TaskPriorityCssClass()
    {
        Query = Query.Where(w => w.TaskPriorityCssClass.ToLower().Contains(Dto.TaskPriorityCssClass.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskPriority.CreatedAt"/> property to include entities created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskPriority.CreatedAt"/> property to include entities created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskPriority.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
