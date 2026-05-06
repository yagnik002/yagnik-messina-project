namespace Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

public class CreateStudioFormKeyboardMappingRequest
{
    public string KeyCombination { get; set; }
    public Guid StudioFormComponentId { get; set; }
}
