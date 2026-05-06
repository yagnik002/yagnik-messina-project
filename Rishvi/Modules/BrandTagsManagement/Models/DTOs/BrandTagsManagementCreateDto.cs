namespace Rishvi.Modules.BrandTagsManagement.Models.DTOs;

public class BrandTagsCreateDto
{
    public Guid BrandId { get; set; }
    public string BrandName { get; set; }

    public string TagsId { get; set; }
}
