using Rishvi.Modules.EbayCategories.Models.DTOs;

namespace Rishvi.Modules.EbayCategories.ListOrders;

/// <summary>
/// Represents a list order for EbayCategory entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order EbayCategory entities.
/// </remarks>
public class EbayCategoryListOrder : BaseListOrder<EbayCategoryListDto>
{
	/// <summary>
	/// Initializes a new instance of the <see cref="EbayCategoryListOrder"/> class.
	/// </summary>
	/// <param name="query">The queryable collection of EbayCategoryListDto entities.</param>
	/// <param name="dto">The filter data transfer object.</param>
	public EbayCategoryListOrder(IQueryable<EbayCategoryListDto> query, BaseFilterDto dto) : base(query, dto)
	{
	}

	/// <summary>
	/// Orders the query by the EbayCategoryCode property of EbayCategoryListDto.
	/// </summary>
	internal void EbayCategoryCode()
	{
		Query = OrderBy(t => t.EbayCategoryCode);
	}

	/// <summary>
	/// Orders the query by the EbayCategoryName property of EbayCategoryListDto.
	/// </summary>
	internal void EbayCategoryName()
	{
		Query = OrderBy(t => t.EbayCategoryName);
	}

	/// <summary>
	/// Orders the query by the GenderText property of EbayCategoryListDto.
	/// </summary>
	internal void Gender()
	{
		Query = OrderBy(t => t.GenderText);
	}

	/// <summary>
	/// Orders the query by the CategoryName property of EbayCategoryListDto.
	/// </summary>
	internal void Category()
	{
		Query = OrderBy(t => t.CategoryName);
	}

	/// <summary>
	/// Orders the query by the CreatedBy property of EbayCategoryListDto.
	/// </summary>
	internal void AddedBy()
	{
		Query = OrderBy(t => t.CreatedBy);
	}

	/// <summary>
	/// Orders the query by the CreatedAt property of EbayCategoryListDto.
	/// </summary>
	internal void CreatedAt()
	{
		Query = OrderBy(t => t.CreatedAt);
	}
}
