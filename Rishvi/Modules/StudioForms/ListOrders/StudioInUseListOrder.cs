using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.ListOrders;

/// <summary>
/// Represents a list order for studios in use.
/// </summary>
/// <typeparam name="StudioInUseListDto">The type of the data transfer object for studios in use.</typeparam>
public class StudioInUseListOrder : BaseListOrder<StudioInUseListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioInUseListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="StudioInUseListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public StudioInUseListOrder(IQueryable<StudioInUseListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by studio name.
    /// </summary>
    internal void StudioName()
    {
        Query = OrderBy(t => t.StudioName);
    }

    /// <summary>
    /// Orders the query by user name.
    /// </summary>
    internal void UserName()
    {
        Query = OrderBy(t => t.UserName);
    }
}
