namespace Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

public class UpdateStudioFormKeyboardMappingRequest
{
    public Guid Id { get; set; }
    public string KeyCombination { get; set; }
    public Guid StudioFormComponentId { get; set; }
}
