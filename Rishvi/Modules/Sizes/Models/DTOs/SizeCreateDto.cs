namespace Rishvi.Modules.Sizes.Models.DTOs;

public class SizeCreateDto
{
    public Guid CategoryId { get; set; }
    public Guid GenderId { get; set; }
    public string SizeName { get; set; }
    public string SizeTitle { get; set; }
}

public class SizeImportCreateDto
{
    public string Gender { get; set; }
    public string Category { get; set; }
    public string SizeName { get; set; }
    public string SizeTitle { get; set; }
    public Guid CreatedById { get; set; }
}
