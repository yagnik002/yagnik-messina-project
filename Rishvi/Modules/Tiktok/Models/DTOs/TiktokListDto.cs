namespace Rishvi.Modules.Tiktok.Models.DTOs;

public class TiktokListDto
{
    public Guid Id { get; set; }
    public string CategoryName { get; set; }
    public string CategoryCode { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
