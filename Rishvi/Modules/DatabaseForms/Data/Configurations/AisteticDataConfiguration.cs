using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.Data.Configurations;

/// <summary>
/// Configures the entity type for <see cref="AisteticData"/>.
/// </summary>
public class AisteticDataConfiguration : Core.Data.IEntityTypeConfiguration<AisteticData>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="AisteticData"/> entity.
    /// </summary>
    /// <param name="builder">The builder to be used to configure the entity type.</param>
    public void Map(EntityTypeBuilder<AisteticData> builder)
    {
        builder
            .Property(x => x.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(t => t.Message)
            .HasMaxLength(500);

        builder
            .Property(t => t.AisteticId)
            .HasMaxLength(500);

        builder
            .Property(t => t.AnnotatedImg)
            .HasMaxLength(2000);

        builder.Property(t => t.Accents)
        .HasMaxLength(2000);

        builder
            .Property(t => t.AccentsConfidence)
            .HasMaxLength(10);

        builder.Property(t => t.Brand)
        .HasMaxLength(500);

        builder
            .Property(t => t.BrandConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Category)
            .HasMaxLength(500);

        builder
            .Property(t => t.CategoryConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Closure)
            .HasMaxLength(500);

        builder
            .Property(t => t.ClosureConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.ClosureAlternatives)
            .HasMaxLength(2000);

        builder
            .Property(t => t.Colour)
            .HasMaxLength(500);

        builder
            .Property(t => t.ColourConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.ColourAlternatives)
            .HasMaxLength(2000);

        builder
            .Property(t => t.EbayCategory)
            .HasMaxLength(500);

        builder
            .Property(t => t.EbayCategoryConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.FabricType)
            .HasMaxLength(500);

        builder
            .Property(t => t.FabricTypeConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.FabricTypeAlternatives)
            .HasMaxLength(2000);

        builder
            .Property(t => t.Features)
            .HasMaxLength(2000);

        builder
            .Property(t => t.FeaturesConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Fit)
            .HasMaxLength(500);

        builder
            .Property(t => t.FitConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.FitAlternatives)
            .HasMaxLength(2000);

        builder
            .Property(t => t.Gender)
            .HasMaxLength(500);

        builder
            .Property(t => t.GenderConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.ItemType)
            .HasMaxLength(500);

        builder
            .Property(t => t.ItemTypeConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.ItemTypeAlternatives)
            .HasMaxLength(2000);

        builder
            .Property(t => t.Material)
            .HasMaxLength(500);

        builder
            .Property(t => t.MaterialConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Model)
            .HasMaxLength(500);

        builder
            .Property(t => t.ModelConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Neckline)
            .HasMaxLength(500);

        builder
            .Property(t => t.NecklineConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Pattern)
            .HasMaxLength(500);

        builder
            .Property(t => t.PatternConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.SleeveLength)
            .HasMaxLength(500);

        builder
            .Property(t => t.SleeveLengthConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Style)
            .HasMaxLength(500);

        builder
            .Property(t => t.StyleConfidence)
            .HasMaxLength(10);

        builder
            .Property(t => t.Measurements)
            .HasMaxLength(2500);

        builder
            .Property(t => t.Description)
            .HasMaxLength(2500);

        builder.Property(t => t.Condition)
            .HasMaxLength(2500);

        builder.Property(t => t.WashingInstructions)
            .HasMaxLength(2500);

        builder.Property(t => t.CountryOfManufacture)
            .HasMaxLength(50);

        builder.Property(t => t.ExactMaterialComposition)
            .HasMaxLength(2500);

        builder
            .Property(t => t.RetryCount)
            .HasDefaultValue(0);
    }
}
