using Rishvi.Modules.Notes.Models.DTOs;

namespace Rishvi.Modules.Notes.ListOrders;

/// <summary>
/// Represents a list order for notes, inheriting from <see cref="BaseListOrder{NotesListDto}"/>.
/// </summary>
public class NotesListOrder : BaseListOrder<NotesListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotesListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of <see cref="NotesListDto"/>.</param>
    /// <param name="dto">The base filter data transfer object.</param>
    public NotesListOrder(IQueryable<NotesListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the notes by the note name.
    /// </summary>
    internal void NoteName()
    {
        Query = OrderBy(t => t.NoteName);
    }

    /// <summary>
    /// Orders the notes by the user who added them.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the notes by the date they were created.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
