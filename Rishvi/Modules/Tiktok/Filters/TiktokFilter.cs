using Rishvi.Modules.Tiktok.Models.DTOs;

namespace Rishvi.Modules.Tiktok.Filters;

/// <summary>
/// Represents a filter for querying <see cref="TiktokListDto"/> entities based on the specified criteria.
/// </summary>
public class TiktokFilter : BaseFilter<TiktokListDto, TiktokFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TiktokFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="TiktokListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public TiktokFilter(IQueryable<TiktokListDto> query, TiktokFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="TiktokListDto.CategoryName"/> property.
    /// </summary>
    internal void CategoryName()
    {
        Query = Query.Where(w => w.CategoryName.ToLower().Contains(Dto.CategoryName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TiktokListDto.CategoryCode"/> property.
    /// </summary>
    internal void CategoryCode()
    {
        Query = Query.Where(w => w.CategoryCode.ToLower().Contains(Dto.CategoryCode.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="TiktokListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
