namespace Rishvi.Modules.ConditionComments.Models.DTOs;

public class ConditionCommentFilterDto : BaseFilterDto
{
    public ConditionCommentFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string ConditionCommentName { get; set; }
    public Guid? CreatedById { get; set; }
}
