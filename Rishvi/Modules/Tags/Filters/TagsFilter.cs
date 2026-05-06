using Rishvi.Modules.Tags.Models.DTOs;

namespace Rishvi.Modules.Tags.Filters;

/// <summary>
/// Represents a filter for querying <see cref="TagsListDto"/> entities based on the specified criteria.
/// </summary>
public class TagsFilter : BaseFilter<TagsListDto, TagsFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TagsFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="TagsListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public TagsFilter(IQueryable<TagsListDto> query, TagsFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="TagsListDto.TagsName"/> property.
    /// </summary>
    internal void TagsName()
    {
        Query = Query.Where(w => w.TagsName.ToLower().Contains(Dto.TagsName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TagsListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
