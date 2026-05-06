using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.BrandTagsManagement.Models;

public class BrandTags : IModificationHistory
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public LookUp Brand { get; set; }
    public string TagsId { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
