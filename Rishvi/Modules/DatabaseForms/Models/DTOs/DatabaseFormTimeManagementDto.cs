namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormTimeManagementDto
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public Guid DatabaseFormId { get; set; }
}
