using Rishvi.Modules.Sizes.Models.DTOs;

namespace Rishvi.Modules.Sizes.ListOrders;

/// <summary>
/// Represents a list order for sizes, inheriting from <see cref="BaseListOrder{SizeListDto}"/>.
/// </summary>
public class SizeListOrder : BaseListOrder<SizeListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SizeListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="SizeListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public SizeListOrder(IQueryable<SizeListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by size name.
    /// </summary>
    internal void SizeName()
    {
        Query = OrderBy(t => t.SizeName);
    }

    /// <summary>
    /// Orders the query by size title.
    /// </summary>
    internal void SizeTitle()
    {
        Query = OrderBy(t => t.SizeTitle);
    }

    /// <summary>
    /// Orders the query by gender text.
    /// </summary>
    internal void Gender()
    {
        Query = OrderBy(t => t.GenderText);
    }

    /// <summary>
    /// Orders the query by category name.
    /// </summary>
    internal void Category()
    {
        Query = OrderBy(t => t.CategoryName);
    }

    /// <summary>
    /// Orders the query by the user who added the size.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the creation date.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
