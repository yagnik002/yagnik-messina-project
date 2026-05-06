using Rishvi.Modules.LookUps.Models;

using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.ExpressionBuilder.Models;

public class ExpressionForApplicableField : IModificationHistory
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; }
    public bool IsActive { get; set; } = true;
    public string BaseTable { get; set; }
    public string? IdColumnName { get; set; }
    public string? NameColumnName { get; set; }
    public int? LookupMasterId { get; set; }
    public LookUpMaster LookUpMaster { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

