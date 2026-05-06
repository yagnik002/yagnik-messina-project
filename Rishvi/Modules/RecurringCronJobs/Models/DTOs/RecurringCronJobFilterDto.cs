namespace Rishvi.Modules.RecurringCronJobs.Models.DTOs;
public class RecurringCronJobFilterDto : BaseFilterDto
{
    public RecurringCronJobFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string RecurringCronJobTitle { get; set; }
}
