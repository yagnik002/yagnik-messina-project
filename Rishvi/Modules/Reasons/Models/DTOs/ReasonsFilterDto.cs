namespace Rishvi.Modules.Reasons.Models.DTOs;

public class ReasonsFilterDto : BaseFilterDto
{
    public ReasonsFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string Reason { get; set; }
    public Guid? CreatedById { get; set; }
}
