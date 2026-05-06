using Rishvi.Modules.Tasks.Models.DTO;

using Task = Rishvi.Modules.Tasks.Models.Task;

namespace Rishvi.Modules.Tasks.Filters;

/// <summary>
/// Represents a filter for querying <see cref="Task"/> entities based on the specified criteria.
/// </summary>
public class TaskFilter : BaseFilter<Task, TaskFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="Task"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public TaskFilter(IQueryable<Task> query, TaskFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="Task.TaskTitle"/> property.
    /// </summary>
    internal void TaskTitle()
    {
        Query = Query.Where(w => w.TaskTitle.ToLower().Contains(Dto.TaskTitle.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.TaskDescription"/> property.
    /// </summary>
    internal void TaskDescription()
    {
        Query = Query.Where(w => w.TaskDescription.ToLower().Contains(Dto.TaskDescription.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.Sequence"/> property.
    /// </summary>
    internal void Sequence()
    {
        Query = Query.Where(w => w.Sequence.ToLower().Contains(Dto.Sequence.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.CurrentTaskStatusId"/> property.
    /// </summary>
    internal void CurrentTaskStatusId()
    {
        Query = Query.Where(w => w.CurrentTaskStatusId == Dto.CurrentTaskStatusId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.TaskTypeId"/> property.
    /// </summary>
    internal void TaskTypeId()
    {
        Query = Query.Where(w => w.TaskTypeId == Dto.TaskTypeId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.TaskPriorityId"/> property.
    /// </summary>
    internal void TaskPriorityId()
    {
        Query = Query.Where(w => w.TaskPriorityId == Dto.TaskPriorityId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.CreatedAt"/> property for tasks created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.CreatedAt"/> property for tasks created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Task.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
