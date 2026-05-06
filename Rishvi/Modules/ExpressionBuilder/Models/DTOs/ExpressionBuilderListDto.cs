namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionBuilderListDto
{
    public Guid Id { get; set; }
    public Guid ExpressionForId { get; set; }
    public string ExpressionForName { get; set; }
    public string ExpressionValue { get; set; }
    public string ExpressionResult { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
