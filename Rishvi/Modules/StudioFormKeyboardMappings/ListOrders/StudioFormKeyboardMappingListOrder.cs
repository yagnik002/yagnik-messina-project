using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.ListOrders;

/// <summary>
/// Represents a class that handles ordering of a list of StudioFormKeyboardMappings.
/// Inherits from <see cref="BaseListOrder{StudioFormKeyboardMappingListDto}"/>.
/// </summary>
public class StudioFormKeyboardMappingListOrder : BaseListOrder<StudioFormKeyboardMappingListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormKeyboardMappingListDto"/> class.
    /// </summary>
    /// <param name="query">The queryable list of <see cref="StudioFormKeyboardMappingListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public StudioFormKeyboardMappingListOrder(
        IQueryable<StudioFormKeyboardMappingListDto> query,
        BaseFilterDto dto)
        : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the StudioFormKeyboardMapping.
    /// </summary>
    internal void KeyCombination()
    {
        Query = OrderBy(t => t.KeyCombination);
    }
        
    /// <summary>
    /// Orders the query by the user who added the StudioFormKeyboardMapping.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the creation date of the StudioFormKeyboardMapping.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
