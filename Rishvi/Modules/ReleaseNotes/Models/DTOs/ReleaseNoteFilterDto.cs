namespace Rishvi.Modules.ReleaseNotes.Models.DTOs;

public class ReleaseNoteFilterDto : BaseFilterDto
{
    public ReleaseNoteFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
}
