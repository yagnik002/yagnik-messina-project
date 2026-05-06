namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class ResizeAssignedImageDto
{
    public Guid DatabaseFormId { get; set; }
    public string ImageLink { get; set; }
    public Guid assignedImageId { get; set; }
}
