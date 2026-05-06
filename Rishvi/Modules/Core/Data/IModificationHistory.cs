namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Modification History
/// </summary>
public interface IModificationHistory
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}
