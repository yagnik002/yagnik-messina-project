using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.ListOrders;

/// <summary>
/// Represents a class that provides ordering functionality for a list of StudioFormGroupByListDto objects.
/// Inherits from the BaseListOrder class.
/// </summary>
public class StudioFormGroupByListOrder : BaseListOrder<StudioFormGroupByListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormGroupByListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of StudioFormGroupByListDto objects.</param>
    /// <param name="dto">The filter criteria for the list order.</param>
    public StudioFormGroupByListOrder(IQueryable<StudioFormGroupByListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the StudioName property.
    /// </summary>
    internal void StudioName()
    {
        Query = OrderBy(t => t.StudioName);
    }

    /// <summary>
    /// Orders the query by the UserName property.
    /// </summary>
    internal void User()
    {
        Query = OrderBy(t => t.UserName);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
