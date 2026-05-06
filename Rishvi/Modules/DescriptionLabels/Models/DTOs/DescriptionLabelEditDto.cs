namespace Rishvi.Modules.DescriptionLabels.Models.DTOs;

public class DescriptionLabelEditDto
{
    public Guid Id { get; set; }
    public string DescriptionLabelName { get; set; }
    public Guid? SizeId { get; set; }
    public bool IsActive { get; set; }
}
