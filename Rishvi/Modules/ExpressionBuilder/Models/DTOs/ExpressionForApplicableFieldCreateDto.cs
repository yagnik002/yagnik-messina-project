namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForApplicableFieldCreateDto
{
    public string Name { get; set; }
    public string? BaseTable { get; set; }
    public string? IdColumnName { get; set; }
    public string? NameColumnName { get; set; }
    public int? LookupMasterId { get; set; }
}

public class ExpressionForApplicableFieldImportCreateDto
{
    public string Name { get; set; }
    public string? BaseTable { get; set; }
    public string? IdColumnName { get; set; }
    public string? NameColumnName { get; set; }
    public int? LookupMasterId { get; set; }
    public Guid CreatedById { get; set; }
}
