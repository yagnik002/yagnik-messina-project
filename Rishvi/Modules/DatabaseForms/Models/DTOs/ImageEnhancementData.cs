namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class ImageEnhancementData
{
    public string OriginalImageUrl { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public string BucketName { get; set; }
    public string EditedImageFolderPath { get; set; }
    public string ImageConversionApiBaseUrl { get; set; }
    public string ImageProcessConfig { get; set; }
} 
