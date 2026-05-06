using Rishvi.Modules.Users.Models.DTOs;

namespace Rishvi.Modules.Users.ListOrders;

/// <summary>
/// Represents a list order for user administration.
/// </summary>
public class UserAdminListOrder : BaseListOrder<UserAdminListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserAdminListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="UserAdminListDto"/>.</param>
    /// <param name="dto">The base filter DTO.</param>
    public UserAdminListOrder(IQueryable<UserAdminListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by UserId.
    /// </summary>
    internal void UserId()
    {
        Query = OrderBy(t => t.UserId);
    }

    /// <summary>
    /// Orders the query by Firstname.
    /// </summary>
    internal void Firstname()
    {
        Query = OrderBy(t => t.Firstname);
    }

    /// <summary>
    /// Orders the query by Lastname.
    /// </summary>
    internal void Lastname()
    {
        Query = OrderBy(t => t.Lastname);
    }

    /// <summary>
    /// Orders the query by EmailAddress.
    /// </summary>
    internal void EmailAddress()
    {
        Query = OrderBy(t => t.EmailAddress);
    }

    /// <summary>
    /// Orders the query by Username.
    /// </summary>
    internal void Username()
    {
        Query = OrderBy(t => t.Username);
    }

    /// <summary>
    /// Orders the query by Company.
    /// </summary>
    internal void Company()
    {
        Query = OrderBy(t => t.Company);
    }

    /// <summary>
    /// Orders the query by IsActive.
    /// </summary>
    internal void IsActive()
    {
        Query = OrderBy(t => t.IsActive);
    }

    /// <summary>
    /// Orders the query by CreatedAt.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by UpdatedAt.
    /// </summary>
    internal void UpdatedAt()
    {
        Query = OrderBy(t => t.UpdatedAt);
    }
}
