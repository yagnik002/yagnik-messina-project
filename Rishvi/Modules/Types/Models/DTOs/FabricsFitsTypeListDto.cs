namespace Rishvi.Modules.Types.Models.DTOs;

public class FabricsFitsTypeListDto
{
    public Guid Id { get; set; }
    public Guid GenderId { get; set; }
    public string GenderText { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public Guid EbayCategoryId { get; set; }
    public string EbayCategoryName { get; set; }

    public string FabricsFitsName { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
