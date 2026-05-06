using Rishvi.Modules.Devices.Models.DTOs;

namespace Rishvi.Modules.Devices.Filters;

/// <summary>
/// Represents a filter for querying <see cref="DevicesListDto"/> entities based on the specified criteria.
/// </summary>
public class DevicesFilter : BaseFilter<DevicesListDto, DevicesFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DevicesFilterDto"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="DevicesListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public DevicesFilter(IQueryable<DevicesListDto> query, DevicesFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="DevicesFilterDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
