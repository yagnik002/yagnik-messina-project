namespace Rishvi.Modules.ConditionComments.Models.DTOs;

public class ConditionCommentEditDto
{
    public Guid Id { get; set; }
    public string ConditionCommentName { get; set; }
    public bool IsActive { get; set; }
}
