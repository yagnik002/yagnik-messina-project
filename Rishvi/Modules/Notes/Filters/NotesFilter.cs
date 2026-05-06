using Rishvi.Modules.Notes.Models.DTOs;

namespace Rishvi.Modules.Notes.Filters;

/// <summary>
/// Represents a filter for querying <see cref="NotesListDto"/> entities based on the specified criteria.
/// </summary>
public class NotesFilter : BaseFilter<NotesListDto, NotesFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotesFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="NotesListDto"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public NotesFilter(IQueryable<NotesListDto> query, NotesFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="NotesListDto.NoteName"/> property.
    /// </summary>
    internal void NoteName()
    {
        Query = Query.Where(w => w.NoteName.ToLower().Contains(Dto.NoteName.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="NotesListDto.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
