namespace Rishvi.Modules.Reasons.Models.DTOs;

public class ReasonsGetByIdDto
{
    public Guid Id { get; set; }
    public string Reason { get; set; }
        
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
        
    public DateTime CreatedAt { get; set; }
}