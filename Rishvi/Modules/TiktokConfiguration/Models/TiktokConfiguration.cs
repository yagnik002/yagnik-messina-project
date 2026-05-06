using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations.Schema;

namespace Rishvi.Modules.TiktokConfiguration.Models;

public class TiktokConfiguration : IModificationHistory
{
    public Guid Id { get; set; }

    [Column(TypeName = "decimal(18, 5)")]
    public decimal Pricing { get; set; }

    public int NoOfTtemplateCreation { get; set; }
    public string ChannelTitleAdjustmentPrefix { get; set; }
    public string ChannelTitleAdjustmentSuffix { get; set; }
    public string SKUExclusionList { get; set; }
    public string TitleExclusionList { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
