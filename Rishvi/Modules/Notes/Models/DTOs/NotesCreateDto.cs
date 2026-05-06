namespace Rishvi.Modules.Notes.Models.DTOs;

public class NotesCreateDto
{
    public string NoteName { get; set; }
}

public class NotesImportCreateDto
{
    public string NoteName { get; set; }
    public Guid CreatedById { get; set; }
}
