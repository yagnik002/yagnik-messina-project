namespace Rishvi.Modules.Notes.Models.DTOs;

public class NotesFilterDto : BaseFilterDto
{
    public NotesFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string NoteName { get; set; }
    public Guid? CreatedById { get; set; }
}
