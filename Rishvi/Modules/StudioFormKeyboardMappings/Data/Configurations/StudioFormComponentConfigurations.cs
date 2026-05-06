using Rishvi.Modules.StudioFormKeyboardMappings.Models;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Data.Configurations;

public class StudioFormComponentConfigurations : Core.Data.IEntityTypeConfiguration<StudioFormComponent>
{
    public void Map(EntityTypeBuilder<StudioFormComponent> builder)
    {
        builder
            .ToTable("StudioFormComponents");
        
        builder
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");
        
        builder
            .Property(p => p.StudioFormComponentName)
            .IsRequired()
            .HasMaxLength(500);
        
        builder
            .Property(p => p.HtmlId)
            .IsRequired()
            .HasMaxLength(500);

        builder
            .Property(p => p.IsActive)
            .HasDefaultValue(true);
    }
}
