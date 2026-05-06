namespace Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

public class ListImageProcessingSettingsResponse
{
    public Guid Id { get; set; }
    public ImageTypeEnum ImageType { get; set; }
    public int ImageNumber { get; set; }
    public string ImageName { get; set; }
    public bool ShouldEnhance { get; set; }
    public ImageProcessingOperationTypeEnum OperationType { get; set; }
    public int? ImageNumberToReplaceWith { get; set; }
    public SourceImageTypeEnum? SourceImageType { get; set; }
    public string Prompt { get; set; }
    public string PromptPath { get; set; }
    public string Description { get; set; }
    public Guid ImageProcessingModelId { get; set; }
    public string ImageProcessingModelName { get; set; }
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool IsActive { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
