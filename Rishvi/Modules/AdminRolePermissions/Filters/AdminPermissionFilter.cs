using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Filters;

/// <summary>
/// Represents a filter for querying <see cref="AdminPermission"/> entities based on the specified criteria.
/// </summary>
public class AdminPermissionFilter : BaseFilter<AdminPermission, AdminPermissionFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminPermissionFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="AdminPermission"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public AdminPermissionFilter(IQueryable<AdminPermission> query, AdminPermissionFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminPermission.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.Contains(Dto.Name));
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminPermission.DisplayName"/> property.
    /// </summary>
    internal void DisplayName()
    {
        Query = Query.Where(w => w.DisplayName.Contains(Dto.DisplayName));
    }
}
