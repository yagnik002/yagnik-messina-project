namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class GetDatabaseFormUserIdStudioIdAndDateDto
{
    public Guid UserId { get; set; }
    public Guid StudioId { get; set; }
    public DateTime Date { get; set; }
}