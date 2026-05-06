using Rishvi.Modules.ErrorLogs.Models.DTOs;

namespace Rishvi.Modules.ErrorLogs.ListOrders;

/// <summary>
/// Represents a list order for SystemLogListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order SystemLogListDto entities.
/// </remarks>
public class SystemLogListOrder : BaseListOrder<SystemLogListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SystemLogListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of SystemLogListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public SystemLogListOrder(IQueryable<SystemLogListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of SystemLogListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
