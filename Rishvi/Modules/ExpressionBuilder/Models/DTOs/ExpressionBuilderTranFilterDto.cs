namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionBuilderTranFilterDto : BaseFilterDto
{
    public ExpressionBuilderTranFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public Guid ExpressionForApplicableFieldId { get; set; }
    public string ExpressionForApplicableFieldName { get; set; }
    public string ExpressionForApplicableFieldValue { get; set; }
    public Guid? CreatedById { get; set; }
}
