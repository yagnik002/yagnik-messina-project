namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class DatabaseFormAssignedImageListDto
{
    public Guid Id { get; set; }
    public Guid DatabaseFormId { get; set; }
    public DatabaseFormImagesType DatabaseFormImagesType { get; set; }
    public string ImageLink { get; set; }
    public string ImageName { get; set; }
    public bool? IsSKUReference { get; set; }
    public string? SourceImageName { get; set; }
    public string? SourceImageLink { get; set; }
}


public class DatabaseFormImageListDto
{
    public List<DatabaseFormAssignedImageListDto> AssignedImages { get; set; }
    public List<DatabaseFromPoolImagesDto> PoolImages { get; set; }
    public List<DatabaseFromPoolImagesDto> EditedImages { get; set; }
    public List<DatabaseFromPoolImagesDto> DoNotUseImages { get; set; }
}

public class DatabaseFromPoolImagesDto
{
    public string Img { get; set; }
    public string ImageName { get; set; }
    public bool IsSelected { get; set; }
    public bool IsLast { get; set; }
    public bool IsDoNotUse { get; set; }
}
