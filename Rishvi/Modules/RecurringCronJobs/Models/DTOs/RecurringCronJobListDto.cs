namespace Rishvi.Modules.RecurringCronJobs.Models.DTOs;
public class RecurringCronJobListDto
{
    public Guid Id { get; set; }

    public string RecurringCronJobTitle { get; set; }
    public string Description { get; set; }

    public bool IsActive { get; set; }
    public bool IsManualInvokeAllowed { get; set; }

    public string CreatedBy { get; set; }

    public string HangfireId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastExecution { get; set; }

    public DateTime? NextExecution { get; set; }
}
