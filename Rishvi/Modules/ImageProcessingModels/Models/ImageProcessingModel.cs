namespace Rishvi.Modules.ImageProcessingModels.Models;

public class ImageProcessingModel : IModificationHistory
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Path { get; set; }
    
    public float? GuidanceScale { get; set; }
    public string SafetyTolerance { get; set; }
    
    public string Description { get; set; }
    
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
