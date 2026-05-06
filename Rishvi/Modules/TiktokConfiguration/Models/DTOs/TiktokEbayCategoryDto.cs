namespace Rishvi.Modules.TiktokConfiguration.Models.DTOs;

public class TiktokEbayCategoryDto
{
    public Guid Id { get; set; }

    public string TiktokCategoryName { get; set; }
    public string TiktokCategoryCode { get; set; }

    public string EbayCategoryName { get; set; }
    public string EbayCategoryCode { get; set; }
}
