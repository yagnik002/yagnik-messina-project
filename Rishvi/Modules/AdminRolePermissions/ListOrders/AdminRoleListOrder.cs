using Rishvi.Modules.AdminRolePermissions.Models;

namespace Rishvi.Modules.AdminRolePermissions.ListOrders;

/// <summary>
/// Represents a list order for AdminRole entities.
/// </summary>
public class AdminRoleListOrder : BaseListOrder<AdminRole>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminRoleListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of AdminRole entities.</param>
    /// <param name="dto">The data transfer object containing filter criteria.</param>
    public AdminRoleListOrder(IQueryable<AdminRole> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the Name property of AdminRole.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.Name);
    }
}
