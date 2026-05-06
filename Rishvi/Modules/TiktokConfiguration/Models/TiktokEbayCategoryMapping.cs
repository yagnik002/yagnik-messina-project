using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.Tiktok.Models;

namespace Rishvi.Modules.TiktokConfiguration.Models;

public class TiktokEbayCategoryMapping : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid TiktokCategoryMappingId { get; set; }
    public TiktokCategory TiktokCategoryMapping { get; set; }

    public Guid EbayCategoryMappingId { get; set; }
    public EbayCategory EbayCategoryMapping { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
