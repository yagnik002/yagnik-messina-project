using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.ExpressionBuilder.Models;

public class ExpressionFor : IModificationHistory
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

