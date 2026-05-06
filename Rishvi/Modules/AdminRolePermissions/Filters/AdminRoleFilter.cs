using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Filters;

/// <summary>
/// Represents a filter for querying <see cref="AdminRole"/> entities based on the specified criteria.
/// </summary>
public class AdminRoleFilter : BaseFilter<AdminRole, AdminRoleFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminRoleFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="AdminRole"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public AdminRoleFilter(IQueryable<AdminRole> query, AdminRoleFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminRole.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.Contains(Dto.Name));
    }
}
