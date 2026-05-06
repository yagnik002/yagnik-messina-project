using Rishvi.Modules.StudioDevices.Models.DTOs;

namespace Rishvi.Modules.StudioDevices.ListOrders;

/// <summary>
/// Represents a class that handles ordering of a list of reasons.
/// Inherits from <see cref="BaseListOrder{StudioDevicesListDto}"/>.
/// </summary>
public class StudioDevicesListOrder : BaseListOrder<StudioDevicesListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioDevicesListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable list of <see cref="StudioDevicesListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public StudioDevicesListOrder(
        IQueryable<StudioDevicesListDto> query,
        BaseFilterDto dto)
        : base(query, dto)
    {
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
