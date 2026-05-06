namespace Rishvi.Modules.Tiktok.Models.DTOs;

public class TiktokFilterDto : BaseFilterDto
{
    public TiktokFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string CategoryName { get; set; }
    public string CategoryCode { get; set; }
    public Guid? CreatedById { get; set; }
}
