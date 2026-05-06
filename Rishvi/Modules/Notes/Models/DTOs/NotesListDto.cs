namespace Rishvi.Modules.Notes.Models.DTOs;

public class NotesListDto
{
    public Guid Id { get; set; }
    public string NoteName { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
