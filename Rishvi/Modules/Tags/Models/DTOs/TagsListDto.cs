namespace Rishvi.Modules.Tags.Models.DTOs;

public class TagsListDto
{
    public Guid Id { get; set; }
    public string TagsName { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
