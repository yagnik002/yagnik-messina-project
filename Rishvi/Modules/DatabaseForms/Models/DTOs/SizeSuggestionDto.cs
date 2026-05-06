namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class SizeSuggestionDto
{
    public string Gender { get; set; }
    public string EbayCategoryId { get; set; }
    public Guid DatabaseformId { get; set; }
    public JArray CategoryOptions { get; set; }
}
