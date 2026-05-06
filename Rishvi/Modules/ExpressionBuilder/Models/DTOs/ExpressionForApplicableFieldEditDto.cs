namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForApplicableFieldEditDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? BaseTable { get; set; }
    public string? IdColumnName { get; set; }
    public string? NameColumnName { get; set; }
    public int? LookupMasterId { get; set; }
    public bool IsActive { get; set; }
}
