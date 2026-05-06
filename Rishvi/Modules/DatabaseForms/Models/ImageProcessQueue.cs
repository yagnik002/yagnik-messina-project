using Rishvi.Modules.Core.Data;

namespace Rishvi.Modules.DatabaseForms.Models;

public class ImageProcessQueue : IModificationHistory
{
    public Guid Id { get; set; }

    public string TaskType { get; set; }

    public string TaskStatus { get; set; }

    public int RetryCount { get; set; }

    public string TaskData { get; set; }

    public int Priority { get; set; }

    public string ErrorMessage { get; set; }

    public Guid? DatabaseFormId { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public string Request { get; set; }

    public string Response { get; set; }

    public string ApiUrl { get; set; }
} 
