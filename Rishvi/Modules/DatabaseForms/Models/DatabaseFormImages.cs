namespace Rishvi.Modules.DatabaseForms.Models;

public class DatabaseFormImages : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid DatabaseFormId { get; set; }
    public DatabaseForm DatabaseForm { get; set; }

    public string ImageName { get; set; }
    public string ImageLink { get; set; }

    public DatabaseFormImagesType DatabaseFormImagesType { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsSKUReference { get; set; }
    
    public string? SourceImageName { get; set; }
    public string? SourceImageLink { get; set; }
}

public enum DatabaseFormImagesType
{
    Assigned = 1,
    Pool = 2,
    ImageryAdditions = 3,
    AnnonatedImages = 4,
    EnhancedImage = 5,
    BgRemovedImage = 6
}
