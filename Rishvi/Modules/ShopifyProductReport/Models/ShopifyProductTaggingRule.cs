using Rishvi.Modules.AdminUsers.Models;

namespace Rishvi.Modules.ShopifyProductReport.Models;

public class ShopifyProductTaggingRule : IModificationHistory
{
    public Guid Id { get; set; }
    public string RuleName { get; set; }
    public string TagName { get; set; }
    public string Rule { get; set; }
    
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }
    
    public Guid ModifiedById { get; set; }
    public AdminUser ModifiedBy { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
} 