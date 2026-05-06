using Rishvi.Modules.CategoryOptions.Models.DTOs;

namespace Rishvi.Modules.CategoryOptions.ListOrders;

/// <summary>
/// Represents a list order for CategoryOptionListDto entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order CategoryOptionListDto entities.
/// </remarks>
public class CategoryOptionListOrder : BaseListOrder<CategoryOptionListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryOptionListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of CategoryOptionListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public CategoryOptionListOrder(IQueryable<CategoryOptionListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the CategoryOptionName property of CategoryOptionListDto.
    /// </summary>
    internal void CategoryOptionName()
    {
        Query = OrderBy(t => t.CategoryOptionName);
    }

    /// <summary>
    /// Orders the query by the ShortOrder property of CategoryOptionListDto.
    /// </summary>
    internal void ShortOrder()
    {
        Query = OrderBy(t => t.ShortOrder);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of CategoryOptionListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
