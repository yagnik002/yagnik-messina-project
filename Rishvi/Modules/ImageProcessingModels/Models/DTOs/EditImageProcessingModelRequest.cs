namespace Rishvi.Modules.ImageProcessingModels.Models.DTOs;

public class EditImageProcessingModelRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Path { get; set; }
    public float? GuidanceScale { get; set; }
    public string SafetyTolerance { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
}
