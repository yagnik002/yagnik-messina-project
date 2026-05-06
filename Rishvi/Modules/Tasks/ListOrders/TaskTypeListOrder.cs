using Rishvi.Modules.Tasks.Models;

namespace Rishvi.Modules.Tasks.ListOrders;

/// <summary>
/// Represents a list order for TaskType entities.
/// </summary>
public class TaskTypeListOrder : BaseListOrder<TaskType>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskTypeListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of TaskType entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public TaskTypeListOrder(IQueryable<TaskType> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by TaskTypeName.
    /// </summary>
    internal void TaskTypeName()
    {
        Query = OrderBy(t => t.TaskTypeName);
    }

    /// <summary>
    /// Orders the query by TaskTypeIcon.
    /// </summary>
    internal void TaskTypeIcon()
    {
        Query = OrderBy(t => t.TaskTypeIcon);
    }

    /// <summary>
    /// Orders the query by TaskTypeCssClass.
    /// </summary>
    internal void TaskTypeCssClass()
    {
        Query = OrderBy(t => t.TaskTypeCssClass);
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
