namespace Rishvi.Modules.Types.Models.DTOs;

public class TypeImportCreateDto
{
    public string Gender { get; set; }
    public string Category { get; set; }
    public string EbayCategory { get; set; }
    public string TypeName { get; set; }
    public Guid CreatedById { get; set; }
}
