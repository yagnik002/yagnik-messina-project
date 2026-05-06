using Rishvi.Modules.Reasons.Filters;
using Rishvi.Modules.StudioDevices.Models.DTOs;

namespace Rishvi.Modules.StudioDevices.Filters;

/// <summary>
/// Represents a filter for querying <see cref="StudioDevicesListDto"/> entities based on the specified criteria.
/// </summary>
public class StudioDevicesFilter : BaseFilter<StudioDevicesListDto, StudioDevicesFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReasonsFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="StudioDevicesListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public StudioDevicesFilter(IQueryable<StudioDevicesListDto> query, StudioDevicesFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioDevicesListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
