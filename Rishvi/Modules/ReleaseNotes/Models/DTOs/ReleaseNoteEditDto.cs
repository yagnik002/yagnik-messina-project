namespace Rishvi.Modules.ReleaseNotes.Models.DTOs;

public class ReleaseNoteEditDto
{
    public Guid Id { get; set; }
    
    public string Title { get; set; }
    
    public DateTime ReleaseDate { get; set; }
    
    public string Note { get; set; }
}