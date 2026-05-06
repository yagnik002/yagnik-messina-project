namespace Rishvi.Modules.StudioForms.Models;

public class StudioInUse
{
    public Guid Id { get; set; }
    public Guid StudioId { get; set; }
    public Guid CreatedById { get; set; }
}
