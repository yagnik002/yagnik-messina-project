using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Filters;

/// <summary>
/// Represents a filter for querying <see cref="AdminUser"/> entities based on the specified criteria.
/// </summary>
public class AdminUserFilter : BaseFilter<AdminUser, AdminUserFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminUserFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="AdminUser"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public AdminUserFilter(IQueryable<AdminUser> query, AdminUserFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.Id"/> property.
    /// </summary>
    internal void Id()
    {
        Query = Query.Where(w => w.Id == Dto.Id);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.Contains(Dto.Name));
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.Email"/> property.
    /// </summary>
    internal void Email()
    {
        Query = Query.Where(w => w.Email.Contains(Dto.Email));
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.AdminUsersAdminRoles"/> property and the associated <see cref="AdminRole.Name"/> property.
    /// </summary>
    internal void RoleName()
    {
        Query = Query.Where(w => w.AdminUsersAdminRoles.Select(s => s.AdminRole.Name).Contains(Dto.RoleName));
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.IsActive"/> property.
    /// </summary>
    internal void IsActive()
    {
        Query = Query.Where(w => w.IsActive == Dto.IsActive);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.CreatedAt"/> property for records created after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt >= Dto.FromCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.CreatedAt"/> property for records created before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt <= Dto.ToCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.UpdatedAt"/> property for records updated after the specified date.
    /// </summary>
    internal void FromUpdatedAt()
    {
        Query = Query.Where(w => w.UpdatedAt >= Dto.FromUpdatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.UpdatedAt"/> property for records updated before the specified date.
    /// </summary>
    internal void ToUpdatedAt()
    {
        Query = Query.Where(w => w.UpdatedAt <= Dto.ToUpdatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.LastLoginAt"/> property for records with last login after the specified date.
    /// </summary>
    internal void FromLastLoginAt()
    {
        Query = Query.Where(w => w.LastLoginAt >= Dto.FromLastLoginAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="AdminUser.LastLoginAt"/> property for records with last login before the specified date.
    /// </summary>
    internal void ToLastLoginAt()
    {
        Query = Query.Where(w => w.LastLoginAt <= Dto.ToLastLoginAt);
    }
}
