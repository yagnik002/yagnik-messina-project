namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForApplicableFieldListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? BaseTable { get; set; }
    public string? IdColumnName { get; set; }
    public string? NameColumnName { get; set; }
    public string? LookupMasterName { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
