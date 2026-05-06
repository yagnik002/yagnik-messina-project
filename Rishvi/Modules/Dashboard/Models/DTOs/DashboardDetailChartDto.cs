namespace Rishvi.Modules.Dashboard.Models.DTOs;

public class DashboardDetailChartDto
{
    public string UserIds { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public CustomFilterType FilterType { get; set; }
}

public enum CustomFilterType
{
    StudioForm = 1,
    AvgStudioForm = 2,
    DatabaseForm = 3,
    AvgDatabaseForm = 4,
    ReviewDatabaseForm = 5,
    AvgReviewDatabaseForm = 6

}
