using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.StudioForms.Models;

public class ImportConfiguration
{
    public Guid Id { get; set; }

    public Guid StudioId { get; set; }
    public LookUp Studio { get; set; }
    public int ImportId { get; set; }
    public string FriendlyName { get; set; }
    public string ImportStatus { get; set; }
    public bool IsQueued { get; set; }
    public bool Enabled { get; set; }
    public bool IsNew { get; set; }
}
