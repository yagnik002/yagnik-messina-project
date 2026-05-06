namespace Rishvi.Modules.Types.Models.DTOs;

public class ItemTypeFilterDto : BaseFilterDto
{
    public ItemTypeFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? Id { get; set; }
    public string ItemName { get; set; }

    public Guid? GenderId { get; set; }
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; }
    public Guid? EbayCategoryId { get; set; }
    public Guid? CreatedById { get; set; }
}
