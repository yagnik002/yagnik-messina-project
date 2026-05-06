using Rishvi.Modules.ChangeLog.Models;

namespace Rishvi.Modules.ChangeLog.ListOrders;

/// <summary>
/// Represents a list order for ChangeLogWiseTask entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order ChangeLogWiseTask entities.
/// </remarks>
public class ChangeLogWiseTaskListOrder : BaseListOrder<ChangeLogWiseTask>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogWiseTaskListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of ChangeLogWiseTask entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public ChangeLogWiseTaskListOrder(IQueryable<ChangeLogWiseTask> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the ChangeLogWiseTaskDescription property of ChangeLogWiseTask.
    /// </summary>
    internal void ChangeLogWiseTaskDescription()
    {
        Query = OrderBy(t => t.ChangeLogWiseTaskDescription);
    }

    /// <summary>
    /// Orders the query by the ChangeLogDescription property of the related ChangeLog entity.
    /// </summary>
    internal void ChangeLogDescription()
    {
        Query = OrderBy(t => t.ChangeLog.ChangeLogDescription);
    }

    /// <summary>
    /// Orders the query by the Name property of the CreatedBy user.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of ChangeLogWiseTask.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
