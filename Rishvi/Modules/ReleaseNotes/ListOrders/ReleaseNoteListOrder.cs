using Rishvi.Modules.ReleaseNotes.Models.DTOs;

namespace Rishvi.Modules.ReleaseNotes.ListOrders;

/// <summary>
/// Represents a list order for release notes.
/// </summary>
/// <seealso cref="BaseListOrder{ReleaseNoteListDto}" />
public class ReleaseNoteListOrder : BaseListOrder<ReleaseNoteListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseNoteListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="ReleaseNoteListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public ReleaseNoteListOrder(
        IQueryable<ReleaseNoteListDto> query,
        BaseFilterDto dto)
        : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the release notes by the creation date.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
