using Rishvi.Modules.ConditionComments.Models;
using Rishvi.Modules.DescriptionLabels.Models;
using Rishvi.Modules.LookUps.Models;


namespace Rishvi.Modules.StudioForms.Models;

public class StudioForm : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid StudioId { get; set; }
    public LookUp Studio { get; set; }

    public Guid UserId { get; set; }
    public AdminUser User { get; set; }

    public string SKU { get; set; }
    public string ConsignmentId { get; set; }
    public string UPC { get; set; }
    public int Quantity { get; set; }
    public decimal? RRP { get; set; }

    public Guid ConditionId { get; set; }
    public LookUp Condition { get; set; }

    public Guid? ConditionCommentId { get; set; }
    public ConditionComment ConditionComments { get; set; }
    public string ConditionComment { get; set; }
    public string ConditionCommentIds { get; set; }
    public Guid? BrandId { get; set; }
    public LookUp Brand { get; set; }

    public Guid? DescriptionLabelId { get; set; }
    public DescriptionLabel DescriptionLabels { get; set; }
    public string DescriptionLabel { get; set; }
    public string DescriptionLabelIds { get; set; }
    public Guid? MaterialId { get; set; }
    public LookUp Material { get; set; }
    public string OtherMaterial { get; set; }

    public Guid GenderId { get; set; }
    public LookUp Gender { get; set; }
    public Guid CategoryId { get; set; }
    public LookUp Category { get; set; }

    public string Notes { get; set; }
    public string NotesIds { get; set; }
    public Guid? NotesId { get; set; }
    public Rishvi.Modules.Notes.Models.Notes Note { get; set; }

    public string Tag { get; set; }
    public string TagsIds { get; set; }
    public Guid? TagsId { get; set; }
    public Rishvi.Modules.Tags.Models.Tags Tags { get; set; }

    public bool IsActive { get; set; }
    public bool IsFetchedInDatabaseForm { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDelete { get; set; }
    public bool IsArchive { get; set; }
    public DateTime? ArchiveDate { get; set; }
    public bool IsBackgroundRemoveImageProcessed { get; set; }
    
    // Used to check if the SKU is imported to Linnworks, and to track the import date
    public bool IsSkuImportedToLinnworks { get; set; }
    public DateTime? SkuImportedToLinnworksAtUtc { get; set; }
    
    // Used to store the SKU bin rack information fetched from Linnworks
    public string SkuBinRack { get; set; }
    public DateTime? SkuBinRackUpdatedAtUtc { get; set; }
}
