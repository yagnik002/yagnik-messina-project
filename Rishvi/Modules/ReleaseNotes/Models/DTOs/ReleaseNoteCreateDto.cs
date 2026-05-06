namespace Rishvi.Modules.ReleaseNotes.Models.DTOs;

public class ReleaseNoteCreateDto
{
    public string Title { get; set; }
    
    public DateTime ReleaseDate { get; set; }
    
    public string Note { get; set; }
}