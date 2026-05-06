namespace Rishvi.Modules.DescriptionLabels.Models.DTOs;

public class DescriptionLabelFilterDto : BaseFilterDto
{
    public DescriptionLabelFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string DescriptionLabelName { get; set; }
    public Guid? CreatedById { get; set; }
}
