namespace Rishvi.Modules.BrandTagsManagement.Models.DTOs;

public class BrandTagsEditDto
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public string BrandName { get; set; }

    public string TagsId { get; set; }
}
