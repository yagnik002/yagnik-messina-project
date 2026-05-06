namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormImageDto
{
    public Guid DatabaseFormId { get; set; }
    public List<string> ImageLink { get; set; }
    public DatabaseFormImagesType DatabaseFormImagesType { get; set; }
}
