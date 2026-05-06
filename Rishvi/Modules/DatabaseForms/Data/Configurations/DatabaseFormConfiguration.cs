using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="DatabaseForm"/>.
/// </summary>
public class DatabaseFormConfiguration : Core.Data.IEntityTypeConfiguration<DatabaseForm>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="DatabaseForm"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<DatabaseForm> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.DatabaseFormTitle)
            .HasMaxLength(1000);

        builder
            .Property(t => t.SKU)
            .HasMaxLength(1000);

        builder
            .Property(t => t.SizeTitle)
            .HasMaxLength(1000);

        builder
            .Property(t => t.DescriptionLabel)
            .HasMaxLength(1000);

        builder
            .Property(t => t.AdditionalConditionRemark)
            .HasMaxLength(1000);

        builder
            .Property(t => t.ConsignmentId)
            .HasMaxLength(500);

        builder
            .Property(t => t.UPC)
            .HasMaxLength(500);

        builder
            .Property(t => t.OtherMaterial)
            .HasMaxLength(500);

        builder
            .Property(t => t.Notes)
            .HasMaxLength(5000);

        builder
            .Property(t => t.IsDelete)
            .HasDefaultValue(false);

        builder
            .Property(t => t.IsAutoAssignedImages)
            .HasDefaultValue(false);

        builder
            .Property(t => t.BrandReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.FabricTypeReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.GenderReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.ImageReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.SizeReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.TypeReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.ModelReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.OtherReviewError)
            .HasDefaultValue(false);

        builder
            .Property(t => t.IsMovedToCollectItems)
            .HasDefaultValue(false);
        
        builder
            .Property(t => t.IncludeAiDescriptionInExport)
            .HasDefaultValue(true);
        
        builder
            .Property(t => t.IncludeAiConditionInExport)
            .HasDefaultValue(true);
        
        builder
            .Property(t => t.IncludeAiDefectsInExport)
            .HasDefaultValue(true);
        
        builder
            .Property(t => t.IncludeAiWashingInstructionsInExport)
            .HasDefaultValue(true);
        
        builder
            .Property(t => t.IncludeAiCountryOfManufactureInExport)
            .HasDefaultValue(true);
        
        builder
            .Property(t => t.IncludeAiExactMaterialCompositionInExport)
            .HasDefaultValue(true);
    }
}
