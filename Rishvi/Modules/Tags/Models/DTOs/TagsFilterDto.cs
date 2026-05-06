namespace Rishvi.Modules.Tags.Models.DTOs;

public class TagsFilterDto : BaseFilterDto
{
    public TagsFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string TagsName { get; set; }
    public Guid? CreatedById { get; set; }
}
