namespace Rishvi.Modules.ShopifyProductReport.Models.DTOs;

public class ShopifyProductTaggingRuleFilterDto : BaseFilterDto
{
    public ShopifyProductTaggingRuleFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    
    public string RuleName { get; set; }
    public string TagName { get; set; }
    public string Rule { get; set; }
    public Guid? CreatedById { get; set; }
}
