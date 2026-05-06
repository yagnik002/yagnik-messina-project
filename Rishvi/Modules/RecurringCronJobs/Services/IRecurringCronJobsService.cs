using Rishvi.Modules.RecurringCronJobs.Models.DTOs;

namespace Rishvi.Modules.RecurringCronJobs.Services;

public interface IRecurringCronJobsService
{
    Task<Result> ListAsync(
        RecurringCronJobFilterDto recurringCronJobFilterDto);

    Task<Result> UpdateCronJobAsync(
        RecurringCronJobEditDto recurringCronJobEditDto);

    Task<Result> CreateIfNotExistsAsync(
        string hangfireJobCode, 
        string jobTitle, 
        IHeaderDictionary header);
    
    Task<Result> RunNowAsync(
        RecurringCronJobRunNowDto recurringCronJobRunNowDto);
}
