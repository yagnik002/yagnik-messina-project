using Rishvi.Modules.DescriptionLabels.Models.DTOs;

namespace Rishvi.Modules.DescriptionLabels.Filters;

/// <summary>
/// Represents a filter for querying <see cref="DescriptionLabelListDto"/> entities based on the specified criteria.
/// </summary>
public class DescriptionLabelFilter : BaseFilter<DescriptionLabelListDto, DescriptionLabelFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DescriptionLabelFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="DescriptionLabelListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public DescriptionLabelFilter(IQueryable<DescriptionLabelListDto> query, DescriptionLabelFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="DescriptionLabelListDto.DescriptionLabelName"/> property.
    /// </summary>
    internal void DescriptionLabelName()
    {
        Query = Query.Where(w => w.DescriptionLabelName.ToLower().Contains(Dto.DescriptionLabelName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="DescriptionLabelListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
