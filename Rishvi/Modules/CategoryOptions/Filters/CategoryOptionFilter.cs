using Rishvi.Modules.CategoryOptions.Models.DTOs;

namespace Rishvi.Modules.CategoryOptions.Filters;

/// <summary>
/// Represents a filter for querying <see cref="CategoryOptionListDto"/> entities based on the specified criteria.
/// </summary>
public class CategoryOptionFilter : BaseFilter<CategoryOptionListDto, CategoryOptionFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryOptionFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="CategoryOptionListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public CategoryOptionFilter(IQueryable<CategoryOptionListDto> query, CategoryOptionFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="CategoryOptionListDto.CategoryOptionName"/> property.
    /// </summary>
    internal void CategoryOptionName()
    {
        Query = Query.Where(w => w.CategoryOptionName.ToLower().Contains(Dto.CategoryOptionName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="CategoryOptionListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CategoryOptionListDto.CreatedAt"/> property to include entities created on or after the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="CategoryOptionListDto.CreatedAt"/> property to include entities created on or before the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }
}
