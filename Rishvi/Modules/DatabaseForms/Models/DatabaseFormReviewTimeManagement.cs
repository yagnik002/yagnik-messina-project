namespace Rishvi.Modules.DatabaseForms.Models;

public class DatabaseFormReviewTimeManagement
{
    public Guid Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public Guid DatabaseFormId { get; set; }
    public DatabaseForm DatabaseForm { get; set; }
    public Guid CreatedById { get; set; }
}
