namespace Rishvi.Modules.DescriptionLabels.Models.DTOs;

public class DescriptionLabelListDto
{
    public Guid Id { get; set; }
    public string DescriptionLabelName { get; set; }
    public string Size { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
