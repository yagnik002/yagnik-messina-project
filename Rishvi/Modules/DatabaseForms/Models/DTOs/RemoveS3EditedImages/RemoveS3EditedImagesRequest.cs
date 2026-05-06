namespace Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;

public class RemoveS3EditedImagesRequest
{
    public Guid StudioId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
