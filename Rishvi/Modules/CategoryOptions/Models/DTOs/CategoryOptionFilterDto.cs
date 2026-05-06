namespace Rishvi.Modules.CategoryOptions.Models.DTOs;

public class CategoryOptionFilterDto : BaseFilterDto
{
    public CategoryOptionFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string CategoryOptionName { get; set; }

    public Guid? CreatedById { get; set; }

    public List<Guid> MasterCategoryIds { get; set; }
}
