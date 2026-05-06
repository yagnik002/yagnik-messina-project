using Rishvi.Modules.Users.Models.DTOs;

namespace Rishvi.Modules.Users.Filters;

/// <summary>
/// Represents a filter for querying <see cref="UserAdminListDto"/> entities based on the specified criteria.
/// </summary>
public class UserAdminFilter : BaseFilter<UserAdminListDto, UserAdminFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserAdminFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="UserAdminListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public UserAdminFilter(IQueryable<UserAdminListDto> query, UserAdminFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.UserId"/> property.
    /// </summary>
    internal void UserId()
    {
        Query = Query.Where(w => w.UserId == Dto.UserId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.Firstname"/> property.
    /// </summary>
    internal void Firstname()
    {
        Query = Query.Where(w => w.Firstname.Contains(Dto.Firstname));
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.Lastname"/> property.
    /// </summary>
    internal void Lastname()
    {
        Query = Query.Where(w => w.Lastname.Contains(Dto.Lastname));
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.EmailAddress"/> property.
    /// </summary>
    internal void EmailAddress()
    {
        Query = Query.Where(w => w.EmailAddress.Contains(Dto.EmailAddress));
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.Username"/> property.
    /// </summary>
    internal void Username()
    {
        Query = Query.Where(w => w.Username.Contains(Dto.Username));
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.Company"/> property.
    /// </summary>
    internal void Company()
    {
        Query = Query.Where(w => w.Company.Contains(Dto.Company));
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.IsActive"/> property.
    /// </summary>
    internal void IsActive()
    {
        Query = Query.Where(w => w.IsActive == Dto.IsActive);
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.CreatedAt"/> property for records created after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt >= Dto.FromCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.CreatedAt"/> property for records created before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt <= Dto.ToCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.UpdatedAt"/> property for records updated after the specified date.
    /// </summary>
    internal void FromUpdatedAt()
    {
        Query = Query.Where(w => w.UpdatedAt >= Dto.FromUpdatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="UserAdminListDto.UpdatedAt"/> property for records updated before the specified date.
    /// </summary>
    internal void ToUpdatedAt()
    {
        Query = Query.Where(w => w.UpdatedAt <= Dto.ToUpdatedAt);
    }
}
