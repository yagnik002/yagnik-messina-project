namespace Rishvi.Modules.ImageProcessingModels.Models.DTOs;

public class GetImageProcessingModelByIdResponse
{
    public Guid Id { get; set; }
    
    public string Name { get; set; }
    public string Path { get; set; }
    public float? GuidanceScale { get; set; }
    public string SafetyTolerance { get; set; }
    public string Description { get; set; }
    
    public bool IsActive { get; set; }
    
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
        
    public DateTime CreatedAt { get; set; }
}
