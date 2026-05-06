namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class MultipleActionPerformDto
{
    public Guid[] userIds { get; set; }
    public Guid[] studioIds { get; set; }
    public DateTime[] dates { get; set; }
    public bool isArchive { get; set; }
}
