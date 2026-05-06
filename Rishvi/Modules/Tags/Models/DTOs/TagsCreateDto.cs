namespace Rishvi.Modules.Tags.Models.DTOs;

public class TagsCreateDto
{
    public string TagsName { get; set; }
}

public class TagsImportCreateDto
{
    public string TagsName { get; set; }
    public Guid CreatedById { get; set; }
}
