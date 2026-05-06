namespace Rishvi.Modules.StudioFormKeyboardMappings.Models;

public class StudioFormComponent : IModificationHistory
{
    public Guid Id { get; set; }
    
    public string StudioFormComponentName { get; set; }
    public string HtmlId { get; set; }
                
    
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
