using Rishvi.Modules.Devices.Models.DTOs;

namespace Rishvi.Modules.Devices.ListOrders;

/// <summary>
/// Represents a class that handles ordering of a list of devices.
/// Inherits from <see cref="BaseListOrder{DevicesListDto}"/>.
/// </summary>
public class DevicesListOrder : BaseListOrder<DevicesListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DevicesListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable list of <see cref="DevicesListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public DevicesListOrder(
        IQueryable<DevicesListDto> query,
        BaseFilterDto dto)
        : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the device id.
    /// </summary>
    internal void DeviceId()
    {
        Query = OrderBy(t => t.DeviceId);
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
