namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionBuilderTranListDto
{
    public Guid Id { get; set; }
    public Guid ExpressionBuilderId { get; set; }
    public string ExpressionBuilderExpressionValue { get; set; }
    public Guid ExpressionForApplicableFieldId { get; set; }
    public string ExpressionForApplicableFieldName { get; set; }
    public string ExpressionForApplicableFieldValue { get; set; }
    public string OptionValue { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
