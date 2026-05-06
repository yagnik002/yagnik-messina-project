namespace Rishvi.Modules.StudioFormKeyboardMappings.Models;

public class StudioFormKeyboardMapping : IModificationHistory
{
    public Guid Id { get; set; }
    
    public string KeyCombination { get; set; }
    
    public Guid StudioFormComponentId { get; set; }
    public StudioFormComponent StudioFormComponent { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
