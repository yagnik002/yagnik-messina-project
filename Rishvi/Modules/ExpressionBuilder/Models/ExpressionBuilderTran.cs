namespace Rishvi.Modules.ExpressionBuilder.Models;

public class ExpressionBuilderTran : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid ExpressionBuilderId { get; set; }
    public ExpressionBuilder ExpressionBuilder { get; set; }

    public Guid ExpressionForApplicableFieldId { get; set; }
    public ExpressionForApplicableField ExpressionForApplicableField { get; set; }

    public string ExpressionForApplicableFieldValue { get; set; }
    public string OptionValue { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
