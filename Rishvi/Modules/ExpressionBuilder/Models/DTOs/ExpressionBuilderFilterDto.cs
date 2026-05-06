namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionBuilderFilterDto : BaseFilterDto
{
    public ExpressionBuilderFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public Guid? ExpressionForId { get; set; }
    public string ExpressionForName { get; set; }
    public string ExpressionValue { get; set; }
    public string ExpressionResult { get; set; }
    public Guid? CreatedById { get; set; }
}
