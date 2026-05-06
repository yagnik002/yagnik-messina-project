namespace Rishvi.Modules.Types.Models.DTOs;

public class TypeImportDto
{
    public ImportType ImportTypeEnum { get; set; }
    public IFormFile ImportFile { get; set; }
}

public enum ImportType
{
    FabricFits = 1,
    Features = 2,
    Items = 3
}
