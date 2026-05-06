namespace Rishvi.Modules.ShopifyProductReport.Models;

public class ShopifyProcessQueue : IModificationHistory
{
    public Guid Id { get; set; }
    public string TaskType { get; set; }
    public string TaskStatus { get; set; }
    public int Priority { get; set; }
    public int RetryCount { get; set; }
    public string TaskData { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
} 