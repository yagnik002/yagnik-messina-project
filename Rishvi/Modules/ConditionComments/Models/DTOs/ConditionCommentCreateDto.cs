namespace Rishvi.Modules.ConditionComments.Models.DTOs;

public class ConditionCommentCreateDto
{
    public string ConditionCommentName { get; set; }
}

public class ConditionCommentImportCreateDto
{
    public string ConditionCommentName { get; set; }
    public Guid CreatedById { get; set; }
}
