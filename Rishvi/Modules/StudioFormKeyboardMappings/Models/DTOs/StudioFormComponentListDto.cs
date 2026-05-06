namespace Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

public class StudioFormComponentListDto
{
    public Guid Id { get; set; }
    public string StudioFormComponentName { get; set; }
    public string HtmlId { get; set; }
    
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
