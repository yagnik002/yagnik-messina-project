namespace Rishvi.Modules.TiktokConfiguration.Models.DTOs;

public class TiktokConfigurationEditDto
{
    public Guid Id { get; set; }
    public decimal Pricing { get; set; }
    public int NoOfTtemplateCreation { get; set; }
    public string ChannelTitleAdjustmentPrefix { get; set; }
    public string ChannelTitleAdjustmentSuffix { get; set; }
    public string SKUExclusionList { get; set; }
    public string TitleExclusionList { get; set; }
}
