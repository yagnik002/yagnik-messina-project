using Rishvi.Modules.Tasks.Models;

namespace Rishvi.Modules.Tasks.ListOrders;

/// <summary>
/// Represents a list order for TaskPriority entities.
/// </summary>
public class TaskPriorityListOrder : BaseListOrder<TaskPriority>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskPriorityListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of TaskPriority entities.</param>
    /// <param name="dto">The filter DTO.</param>
    public TaskPriorityListOrder(IQueryable<TaskPriority> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by TaskPriorityName.
    /// </summary>
    internal void TaskPriorityName()
    {
        Query = OrderBy(t => t.TaskPriorityName);
    }

    /// <summary>
    /// Orders the query by TaskPriorityIcon.
    /// </summary>
    internal void TaskPriorityIcon()
    {
        Query = OrderBy(t => t.TaskPriorityIcon);
    }

    /// <summary>
    /// Orders the query by TaskPriorityCssClass.
    /// </summary>
    internal void TaskPriorityCssClass()
    {
        Query = OrderBy(t => t.TaskPriorityCssClass);
    }

    /// <summary>
    /// Orders the query by IsPending.
    /// </summary>
    internal void IsPending()
    {
        Query = OrderBy(t => t.IsPending);
    }

    /// <summary>
    /// Orders the query by IsCompleted.
    /// </summary>
    internal void IsCompleted()
    {
        Query = OrderBy(t => t.IsCompleted);
    }

    /// <summary>
    /// Orders the query by IsDeployed.
    /// </summary>
    internal void IsDeployed()
    {
        Query = OrderBy(t => t.IsDeployed);
    }

    /// <summary>
    /// Orders the query by the name of the user who added the task.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date of the task.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
