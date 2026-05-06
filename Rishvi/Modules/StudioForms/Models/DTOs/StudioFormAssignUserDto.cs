namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioFormAssignUserDto
{
    public Guid StudioId { get; set; }

    public Guid? AssignedUserId { get; set; }

    public DateTime StudioCreateDate { get; set; }
}
