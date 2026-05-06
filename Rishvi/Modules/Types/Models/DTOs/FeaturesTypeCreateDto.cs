namespace Rishvi.Modules.Types.Models.DTOs;

public class FeaturesTypeCreateDto
{
    public Guid GenderId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid EbayCategoryId { get; set; }
    public string FeatureName { get; set; }
}
