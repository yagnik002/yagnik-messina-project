using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Filters;

/// <summary>
/// Represents a filter for querying <see cref="StudioFormKeyboardMappingListDto"/> entities based on the specified criteria.
/// </summary>
public class StudioFormKeyboardMappingFilter
    : BaseFilter<StudioFormKeyboardMappingListDto, StudioFormKeyboardMappingFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormKeyboardMappingFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="StudioFormKeyboardMappingListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public StudioFormKeyboardMappingFilter(
        IQueryable<StudioFormKeyboardMappingListDto> query,
        StudioFormKeyboardMappingFilterDto dto)
        : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormKeyboardMappingListDto.KeyCombination"/> property.
    /// </summary>
    internal void KeyCombination()
    {
        if (!string.IsNullOrWhiteSpace(Dto.KeyCombination))
        {
            Query = Query.Where(w =>
                w.KeyCombination.ToLower().Contains(Dto.KeyCombination.ToLower()));
        }
    }
    
    /// <summary>
    /// Filters the query based on the <see cref="StudioFormKeyboardMappingListDto.StudioFormComponentId"/> property.
    /// </summary>
    internal void StudioFormComponentId()
    {
        if (Dto.StudioFormComponentId.HasValue)
        {
            Query = Query.Where(w => w.StudioFormComponentId == Dto.StudioFormComponentId.Value);
        }
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormKeyboardMappingListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        if (Dto.CreatedById.HasValue)
        {
            Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
        }
    }
    
    /// <summary>
    /// Filters the query based on the <see cref="StudioFormKeyboardMappingListDto.CreatedAt"/> property to include entities created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioFormKeyboardMappingListDto.CreatedAt"/> property to include entities created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }
}
