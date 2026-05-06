using Rishvi.Modules.ChangeLog.Models;

namespace Rishvi.Modules.ChangeLog.ListOrders;

/// <summary>
/// Represents a list order for ChangeLogs entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order ChangeLogs entities.
/// </remarks>
public class ChangeLogListOrder : BaseListOrder<ChangeLogs>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of ChangeLogs entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public ChangeLogListOrder(IQueryable<ChangeLogs> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the ChangeLogDescription property of ChangeLogs.
    /// </summary>
    internal void ChangeLogDescription()
    {
        Query = OrderBy(t => t.ChangeLogDescription);
    }

    /// <summary>
    /// Orders the query by the VersionNumber property of the Version in ChangeLogs.
    /// </summary>
    internal void VersionNumber()
    {
        Query = OrderBy(t => t.Version.VersionNumber);
    }

    /// <summary>
    /// Orders the query by the Name property of the CreatedBy in ChangeLogs.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of ChangeLogs.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
