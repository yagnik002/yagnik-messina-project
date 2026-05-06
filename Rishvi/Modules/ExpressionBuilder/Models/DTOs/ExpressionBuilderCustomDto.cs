namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionBuilderCustomDto
{
    public Guid ExpressionForId { get; set; }
    public List<dynamic> Data { get; set; }
    public List<ExpressionForApplicableFieldCustom> ExpressionForApplicableFields { get; set; }
}

public class ExpressionForApplicableFieldCustom
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
