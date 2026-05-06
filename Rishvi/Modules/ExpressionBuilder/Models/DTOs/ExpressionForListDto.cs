namespace Rishvi.Modules.ExpressionBuilder.Models.DTOs;

public class ExpressionForListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
