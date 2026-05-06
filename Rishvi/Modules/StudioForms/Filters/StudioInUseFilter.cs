using Rishvi.Modules.StudioForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.Filters;

/// <summary>
/// Represents a filter for querying <see cref="StudioInUse"/> entities based on the specified criteria.
/// </summary>
public class StudioInUseFilter : BaseFilter<StudioInUse, StudioInUseFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioInUseFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="StudioInUse"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public StudioInUseFilter(IQueryable<StudioInUse> query, StudioInUseFilterDto dto) : base(query, dto) { }
}
