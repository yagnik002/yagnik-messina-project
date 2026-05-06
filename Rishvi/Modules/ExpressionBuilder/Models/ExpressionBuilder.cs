namespace Rishvi.Modules.ExpressionBuilder.Models;

public class ExpressionBuilder : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid ExpressionForId { get; set; }
    public ExpressionFor ExpressionFor { get; set; }

    public string ExpressionValue { get; set; }
    public string ExpressionResult { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int Sequence { get; set; }
}
