using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.ListOrders;

/// <summary>
/// Represents a list order for DatabaseFormGroupByListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order DatabaseFormGroupByListDto entities.
/// </remarks>
public class DatabaseFormGroupByListOrder : BaseListOrder<DatabaseFormGroupByListDto>
{
	/// <summary>
	/// Initializes a new instance of the <see cref="DatabaseFormGroupByListOrder"/> class.
	/// </summary>
	/// <param name="query">The queryable collection of DatabaseFormGroupByListDto entities.</param>
	/// <param name="dto">The filter data transfer object.</param>
	public DatabaseFormGroupByListOrder(IQueryable<DatabaseFormGroupByListDto> query, BaseFilterDto dto) : base(query, dto)
	{
	}

	/// <summary>
	/// Orders the query by the StudioName property of DatabaseFormGroupByListDto.
	/// </summary>
	internal void StudioName()
	{
		Query = OrderBy(t => t.StudioName);
	}

	/// <summary>
	/// Orders the query by the UserName property of DatabaseFormGroupByListDto.
	/// </summary>
	internal void User()
	{
		Query = OrderBy(t => t.UserName);
	}

	/// <summary>
	/// Orders the query by the CreatedAt property of DatabaseFormGroupByListDto.
	/// </summary>
	internal void CreatedAt()
	{
		Query = OrderBy(t => t.CreatedAt);
	}
}
