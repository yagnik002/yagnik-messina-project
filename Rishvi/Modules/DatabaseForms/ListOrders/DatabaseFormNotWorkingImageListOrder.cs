using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.ListOrders;

/// <summary>
/// Represents a list order for DatabaseFormNotWorkingImageListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order DatabaseFormNotWorkingImageListDto entities.
/// </remarks>
public class DatabaseFormNotWorkingImageListOrder : BaseListOrder<DatabaseFormNotWorkingImageListDto>
{
	/// <summary>
	/// Initializes a new instance of the <see cref="DatabaseFormNotWorkingImageListOrder"/> class.
	/// </summary>
	/// <param name="query">The queryable collection of DatabaseFormNotWorkingImageListDto entities.</param>
	/// <param name="dto">The filter data transfer object.</param>
	public DatabaseFormNotWorkingImageListOrder(IQueryable<DatabaseFormNotWorkingImageListDto> query, BaseFilterDto dto) : base(query, dto)
	{
	}

	/// <summary>
	/// Orders the query by the IsWorking property of DatabaseFormNotWorkingImageListDto.
	/// </summary>
	internal void IsWorking()
	{
		Query = OrderBy(t => t.IsWorking);
	}

	/// <summary>
	/// Orders the query by the CreatedAt property of DatabaseFormNotWorkingImageListDto.
	/// </summary>
	internal void CreatedAt()
	{
		Query = OrderBy(t => t.CreatedAt);
	}
}
