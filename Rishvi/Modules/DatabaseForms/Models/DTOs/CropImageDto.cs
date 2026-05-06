namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class CropImageDto
{
    public Guid? assignedId { get; set; } = null;
    public string ImageLink { get; set; }
    public string editedImage { get; set; }
}
