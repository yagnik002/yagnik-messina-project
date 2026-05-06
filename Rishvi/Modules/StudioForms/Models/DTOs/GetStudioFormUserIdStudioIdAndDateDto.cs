namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class GetStudioFormUserIdStudioIdAndDateDto
{
    public Guid UserId { get; set; }
    public Guid StudioId { get; set; }
    public DateTime Date { get; set; } 
}