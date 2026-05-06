using Rishvi.Modules.Reasons.Models.DTOs;

namespace Rishvi.Modules.Reasons.ListOrders;

/// <summary>
/// Represents a class that handles ordering of a list of reasons.
/// Inherits from <see cref="BaseListOrder{ReasonsListDto}"/>.
/// </summary>
public class ReasonsListOrder : BaseListOrder<ReasonsListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReasonsListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable list of <see cref="ReasonsListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public ReasonsListOrder(
        IQueryable<ReasonsListDto> query,
        BaseFilterDto dto)
        : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the reason.
    /// </summary>
    internal void Reason()
    {
        Query = OrderBy(t => t.Reason);
    }

    /// <summary>
    /// Orders the query by the user who added the reason.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the creation date of the reason.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
