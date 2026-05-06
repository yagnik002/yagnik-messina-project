namespace Rishvi.Modules.RecurringCronJobs.Models;
public class RecurringCronJob : IModificationHistory
{
    public Guid Id { get; set; }

    public string HangfireId { get; set; }

    public string RecurringCronJobTitle { get; set; }
    public string Description { get; set; }

    public bool IsActive { get; set; }
    
    public bool IsManualInvokeAllowed { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid CreatedById { get; set; }

    public AdminUser CreatedBy { get; set; }
}
