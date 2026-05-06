using Task = Rishvi.Modules.Tasks.Models.Task;

namespace Rishvi.Modules.Tasks.ListOrders;

/// <summary>
/// Represents a class that provides ordering functionality for a list of tasks.
/// Inherits from <see cref="BaseListOrder{Task}"/>.
/// </summary>
public class TasksListOrder : BaseListOrder<Task>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TasksListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of tasks.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public TasksListOrder(IQueryable<Task> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the tasks by their title.
    /// </summary>
    internal void TaskTitle()
    {
        Query = OrderBy(t => t.TaskTitle);
    }

    /// <summary>
    /// Orders the tasks by their description.
    /// </summary>
    internal void TaskDescription()
    {
        Query = OrderBy(t => t.TaskDescription);
    }

    /// <summary>
    /// Orders the tasks by their sequence.
    /// </summary>
    internal void Sequence()
    {
        Query = OrderBy(t => t.Sequence);
    }

    /// <summary>
    /// Orders the tasks by their type name.
    /// </summary>
    internal void TaskTypeName()
    {
        Query = OrderBy(t => t.TaskType.TaskTypeName);
    }

    /// <summary>
    /// Orders the tasks by their status name.
    /// </summary>
    internal void TaskStatusName()
    {
        Query = OrderBy(t => t.CurrentTaskStatus.TaskStatusName);
    }

    /// <summary>
    /// Orders the tasks by their priority name.
    /// </summary>
    internal void TaskPriorityName()
    {
        Query = OrderBy(t => t.TaskPriority.TaskPriorityName);
    }

    /// <summary>
    /// Orders the tasks by the name of the user who added them.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the tasks by their creation date.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
