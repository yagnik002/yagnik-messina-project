namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForFilterDto : BaseFilterDto
{
    public ExpressionForFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string Name { get; set; }
    public Guid? CreatedById { get; set; }
}
