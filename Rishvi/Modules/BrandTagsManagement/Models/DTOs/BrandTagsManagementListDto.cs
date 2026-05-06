namespace Rishvi.Modules.BrandTagsManagement.Models.DTOs;

public class BrandTagsListDto
{
    public Guid Id { get; set; }
    public string BrandName { get; set; }
    public string Tags { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
