namespace Rishvi.Modules.DescriptionLabels.Models.DTOs;

public class DescriptionLabelCreateDto
{
    public string DescriptionLabelName { get; set; }
    public Guid? SizeId { get; set; }
}

public class DescriptionLabelImportCreateDto
{
    public string DescriptionLabelName { get; set; }
    public string Size { get; set; }
    public Guid CreatedById { get; set; }
}
