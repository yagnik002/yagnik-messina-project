namespace Rishvi.Modules.LookUps.Models.DTOs;

public class LookUpCreateDto
{
    public int LookUpMasterId { get; set; }
    public string BrandName { get; set; }
    public Guid CreatedById { get; set; }
}
