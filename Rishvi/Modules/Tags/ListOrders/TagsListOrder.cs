using Rishvi.Modules.Tags.Models.DTOs;

namespace Rishvi.Modules.Tags.ListOrders;

/// <summary>
/// Represents a list order for tags, inheriting from <see cref="BaseListOrder{TagsListDto}"/>.
/// </summary>
public class TagsListOrder : BaseListOrder<TagsListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TagsListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="TagsListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public TagsListOrder(IQueryable<TagsListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the tag name.
    /// </summary>
    internal void TagsName()
    {
        Query = OrderBy(t => t.TagsName);
    }

    /// <summary>
    /// Orders the query by the user who added the tag.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the creation date of the tag.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
