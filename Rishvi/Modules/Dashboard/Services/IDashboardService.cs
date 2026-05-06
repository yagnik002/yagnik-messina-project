using Rishvi.Modules.Dashboard.Models.DTOs;

namespace Rishvi.Modules.Dashboard.Services;

/// <summary>
/// Service for handling dashboard.
/// </summary>
public interface IDashboardService
{
    Task<Result> Get_DashboardDetail(
        DashboardCountDto obj, 
        IHeaderDictionary header);
    
    Task<Result> Get_DashboardChartDetail(
        DashboardDetailChartDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetReviewerAccuracy(
        DashboardDetailChartDto dto, 
        IHeaderDictionary header);
}
