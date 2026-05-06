using TaskStatus = Rishvi.Modules.Tasks.Models.TaskStatus;

namespace Rishvi.Modules.Tasks.ListOrders;

/// <summary>
/// Represents a list order for TaskStatus entities.
/// </summary>
public class TaskStatusListOrder : BaseListOrder<TaskStatus>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskStatusListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of TaskStatus entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public TaskStatusListOrder(IQueryable<TaskStatus> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by TaskStatusName.
    /// </summary>
    internal void TaskStatusName()
    {
        Query = OrderBy(t => t.TaskStatusName);
    }

    /// <summary>
    /// Orders the query by TaskStatusIcon.
    /// </summary>
    internal void TaskStatusIcon()
    {
        Query = OrderBy(t => t.TaskStatusIcon);
    }

    /// <summary>
    /// Orders the query by TaskStatusCssClass.
    /// </summary>
    internal void TaskStatusCssClass()
    {
        Query = OrderBy(t => t.TaskStatusCssClass);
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
    /// Orders the query by the name of the user who added the task status.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date of the task status.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
