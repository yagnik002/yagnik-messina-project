using Rishvi.Modules.ImageProcessingModels.Models;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.ImageProcessingSettings.Models;

public class ImageProcessingSetting : IModificationHistory
{
    public Guid Id { get; set; }
    
    public ImageTypeEnum ImageType { get; set; }
    
    public int ImageNumber { get; set; }
    public string ImageName { get; set; }
    
    public bool ShouldEnhance { get; set; }
    
    public ImageProcessingOperationTypeEnum OperationType { get; set; }
    
    public int? ImageNumberToReplaceWith { get; set; }
    
    public SourceImageTypeEnum SourceImageType { get; set; }
    
    public ImageProcessingModel ImageProcessingModel { get; set; }
    public Guid ImageProcessingModelId { get; set; }
    
    public LookUp? Category { get; set; }
    public Guid? CategoryId { get; set; }
    
    public string PromptPath { get; set; }
    public string Prompt { get; set; }
    
    public string Description { get; set; }
    
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
