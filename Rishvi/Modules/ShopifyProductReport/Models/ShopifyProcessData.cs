namespace Rishvi.Modules.ShopifyProductReport.Models;

public class ShopifyProcessData : IModificationHistory
{
    public Guid Id { get; set; }
    public string ProcessDataFilePath { get; set; }
    public string ProcessType { get; set; }
    public int TotalProcessedRecords { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid ShopifyProcessQueueId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation property
    public ShopifyProcessQueue ShopifyProcessQueue { get; set; }
} 
