using Rishvi.Modules.Sizes.Models;

namespace Rishvi.Modules.DescriptionLabels.Models;

public class DescriptionLabel : IModificationHistory
{
    public Guid Id { get; set; }

    public string DescriptionLabelName { get; set; }
    public bool IsActive { get; set; }
    
    public Guid? SizeId { get; set; }
    public Size? Size { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
