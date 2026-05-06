using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Models.Mappers;

/// <summary>
/// Represents a mapping profile for ExpressionForApplicableField entities.
/// </summary>
public class ExpressionForApplicableFieldMappingProfile : Profile
{
    public ExpressionForApplicableFieldMappingProfile()
    {
        // Create
        CreateMap<ExpressionForApplicableFieldCreateDto, ExpressionForApplicableField>();

        // Edit
        CreateMap<ExpressionForApplicableFieldEditDto, ExpressionForApplicableField>();

        CreateMap<ExpressionForApplicableField, ExpressionForApplicableFieldEditDto>();
    }
}
