namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents a data transfer object that contains lists of Guid Ids
/// </summary>
public class IdsDto
{
    public List<Guid> Ids { get; set; } = new List<Guid>();
}

/// <summary>
/// Represents a Data Transfer Object (DTO) that contains a list of GUIDs and a flag indicating whether the items are archived.
/// </summary>
public class IdsDtoWithFlag
{
    public List<Guid> Ids { get; set; } = new List<Guid>();
    public bool IsArchive { get; set; }
}