namespace Rishvi.Modules.LookUps.Models.DTOs;

public class LookUpListDto
{
    public Guid Id { get; set; }
    public int LookUpMasterId { get; set; }
    public string Name { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
