namespace Rishvi.Modules.StudioForms.Models;

public class StudioManagementTime
{
    public Guid Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public Guid StudioFormId { get; set; }
    public StudioForm StudioForm { get; set; }
    public Guid CreatedById { get; set; }
}
