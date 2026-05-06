using Rishvi.Modules.Tiktok.Models.DTOs;

namespace Rishvi.Modules.Tiktok.ListOrders;

/// <summary>
/// Represents a list order for Tiktok entities.
/// </summary>
/// <typeparam name="TiktokListDto">The type of the Tiktok list DTO.</typeparam>
public class TiktokListOrder : BaseListOrder<TiktokListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TiktokListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of Tiktok list DTOs.</param>
    /// <param name="dto">The base filter DTO.</param>
    public TiktokListOrder(IQueryable<TiktokListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by category name.
    /// </summary>
    internal void CategoryName()
    {
        Query = OrderBy(t => t.CategoryName);
    }

    /// <summary>
    /// Orders the query by category code.
    /// </summary>
    internal void CategoryCode()
    {
        Query = OrderBy(t => t.CategoryCode);
    }

    /// <summary>
    /// Orders the query by the user who added the entry.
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
