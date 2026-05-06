namespace Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

public class StudioFormKeyboardMappingListDto
{
    public Guid Id { get; set; }
    
    public string KeyCombination { get; set; }
    
    public Guid StudioFormComponentId { get; set; }
    public string StudioFormComponentName { get; set; }
    public string HtmlId { get; set; }
    
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
