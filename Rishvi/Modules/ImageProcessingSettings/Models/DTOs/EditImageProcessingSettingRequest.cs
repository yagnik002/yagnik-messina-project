namespace Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

public class EditImageProcessingSettingRequest
{
    public Guid Id { get; set; }
    public ImageTypeEnum ImageType { get; set; }
    public bool ShouldEnhance { get; set; }
    public ImageProcessingOperationTypeEnum OperationType { get; set; }
    public int? ImageNumberToReplaceWith { get; set; }
    public SourceImageTypeEnum? SourceImageType { get; set; }
    public string Prompt { get; set; }
    public string Description { get; set; }
    public Guid ImageProcessingModelId { get; set; }
    public Guid? CategoryId { get; set; }
    public bool IsActive { get; set; }
}
