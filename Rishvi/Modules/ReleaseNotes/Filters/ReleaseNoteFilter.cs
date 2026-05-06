using Rishvi.Modules.ReleaseNotes.Models.DTOs;

namespace Rishvi.Modules.ReleaseNotes.Filters;

/// <summary>
/// Represents a filter for release notes, inheriting from the <see cref="BaseFilter{TListDto, TFilterDto}"/> class.
/// </summary>
/// <typeparam name="ReleaseNoteListDto">The type of the list DTO for release notes.</typeparam>
/// <typeparam name="ReleaseNoteFilterDto">The type of the filter DTO for release notes.</typeparam>
public class ReleaseNoteFilter : BaseFilter<ReleaseNoteListDto, ReleaseNoteFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseNoteFilter"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of release note list DTOs.</param>
    /// <param name="dto">The release note filter DTO.</param>
    public ReleaseNoteFilter(
        IQueryable<ReleaseNoteListDto> query,
        ReleaseNoteFilterDto dto)
        : base(query, dto)
    {
    }
}
