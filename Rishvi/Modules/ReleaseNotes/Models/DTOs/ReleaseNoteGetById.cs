namespace Rishvi.Modules.ReleaseNotes.Models.DTOs;

public class ReleaseNoteGetById
{
    public Guid Id { get; set; }
    
    public string Title { get; set; }
    
    public DateTime ReleaseDate { get; set; }
    
    public string Note { get; set; }
        
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
        
    public DateTime CreatedAt { get; set; }
}