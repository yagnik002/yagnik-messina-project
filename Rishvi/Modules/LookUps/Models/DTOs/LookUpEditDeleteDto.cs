namespace Rishvi.Modules.LookUps.Models.DTOs;

public class LookUpEditDeleteDto
{
    public Guid Id { get; set; }
    public Guid DeleteId { get; set; }
    public int LookUpMasterId { get; set; }
    public string BrandName { get; set; }
}
