namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents a data transfer object with an ID, name, and description.
/// </summary>
public class IdNameDescriptionDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}