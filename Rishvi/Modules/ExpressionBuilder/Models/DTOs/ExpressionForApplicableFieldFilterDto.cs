namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForApplicableFieldFilterDto : BaseFilterDto
{
    public ExpressionForApplicableFieldFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string Name { get; set; }
    public Guid? CreatedById { get; set; }
    public string BaseTable { get; set; }
}
