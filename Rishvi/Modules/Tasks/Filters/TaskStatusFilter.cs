using Rishvi.Modules.Tasks.Models.DTO;

using TaskStatus = Rishvi.Modules.Tasks.Models.TaskStatus;

namespace Rishvi.Modules.Tasks.Filters;

/// <summary>
/// Represents a filter for querying <see cref="TaskStatus"/> entities based on the specified criteria.
/// </summary>
public class TaskStatusFilter : BaseFilter<TaskStatus, TaskStatusFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskStatusFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="TaskStatus"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public TaskStatusFilter(IQueryable<TaskStatus> query, TaskStatusFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="TaskStatus.TaskStatusName"/> property.
    /// </summary>
    internal void TaskStatusName()
    {
        Query = Query.Where(w => w.TaskStatusName.ToLower().Contains(Dto.TaskStatusName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskStatus.TaskStatusIcon"/> property.
    /// </summary>
    internal void TaskStatusIcon()
    {
        Query = Query.Where(w => w.TaskStatusIcon.ToLower().Contains(Dto.TaskStatusIcon.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskStatus.TaskStatusCssClass"/> property.
    /// </summary>
    internal void TaskStatusCssClass()
    {
        Query = Query.Where(w => w.TaskStatusCssClass.ToLower().Contains(Dto.TaskStatusCssClass.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskStatus.CreatedAt"/> property to include entities created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskStatus.CreatedAt"/> property to include entities created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="TaskStatus.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
