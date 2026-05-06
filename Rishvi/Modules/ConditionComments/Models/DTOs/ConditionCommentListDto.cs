namespace Rishvi.Modules.ConditionComments.Models.DTOs;

public class ConditionCommentListDto
{
    public Guid Id { get; set; }
    public string ConditionCommentName { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
