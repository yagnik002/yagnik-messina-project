using Rishvi.Modules.BrandTagsManagement.Models.DTOs;

namespace Rishvi.Modules.BrandTagsManagement.Filters;

/// <summary>
/// Represents a filter for querying <see cref="BrandTagsListDto"/> entities based on the specified criteria.
/// </summary>
public class BrandTagsManagementFilter : BaseFilter<BrandTagsListDto, BrandTagsFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BrandTagsManagementFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="BrandTagsListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public BrandTagsManagementFilter(IQueryable<BrandTagsListDto> query, BrandTagsFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="BrandTagsListDto.BrandName"/> property.
    /// </summary>
    internal void BrandName()
    {
        Query = Query.Where(w => w.BrandName.ToLower().Contains(Dto.BrandName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="BrandTagsListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
