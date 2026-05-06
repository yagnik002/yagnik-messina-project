using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Models.Mappers;

/// <summary>
/// Represents a mapping profile for ExpressionFor entities.
/// </summary>
public class ExpressionForMappingProfile : Profile
{
    public ExpressionForMappingProfile()
    {
        // Create
        CreateMap<ExpressionForCreateDto, ExpressionFor>();

        // Edit
        CreateMap<ExpressionForEditDto, ExpressionFor>();

        CreateMap<ExpressionFor, ExpressionForEditDto>();
    }
}
