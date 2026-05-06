namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForCreateDto
{
    public string Name { get; set; }
}

public class ExpressionForImportCreateDto
{
    public string Name { get; set; }
    public Guid CreatedById { get; set; }
}
