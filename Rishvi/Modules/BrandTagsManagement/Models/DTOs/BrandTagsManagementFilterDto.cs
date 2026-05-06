namespace Rishvi.Modules.BrandTagsManagement.Models.DTOs;

public class BrandTagsFilterDto : BaseFilterDto
{
    public BrandTagsFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string BrandName { get; set; }
    public Guid? CreatedById { get; set; }
}
