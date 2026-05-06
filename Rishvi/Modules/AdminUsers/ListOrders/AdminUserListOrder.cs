namespace Rishvi.Modules.AdminUsers.ListOrders;

/// <summary>
/// Represents a list order for AdminUser entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order AdminUser entities.
/// </remarks>
public class AdminUserListOrder : BaseListOrder<AdminUser>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminUserListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of AdminUser entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public AdminUserListOrder(IQueryable<AdminUser> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the Id property of AdminUser.
    /// </summary>
    internal void Id()
    {
        Query = OrderBy(t => t.Id);
    }

    /// <summary>
    /// Orders the query by the Name property of AdminUser.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.Name);
    }

    /// <summary>
    /// Orders the query by the Email property of AdminUser.
    /// </summary>
    internal void Email()
    {
        Query = OrderBy(t => t.Email);
    }

    /// <summary>
    /// Orders the query by the IsActive property of AdminUser.
    /// </summary>
    internal void IsActive()
    {
        Query = OrderBy(t => t.IsActive);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of AdminUser.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by the UpdatedAt property of AdminUser.
    /// </summary>
    internal void UpdatedAt()
    {
        Query = OrderBy(t => t.UpdatedAt);
    }

    /// <summary>
    /// Orders the query by the LastLoginAt property of AdminUser.
    /// </summary>
    internal void LastLoginAt()
    {
        Query = OrderBy(t => t.LastLoginAt);
    }
}
