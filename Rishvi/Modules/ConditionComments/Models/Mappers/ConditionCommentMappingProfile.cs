using Rishvi.Modules.ConditionComments.Models.DTOs;

namespace Rishvi.Modules.ConditionComments.Models.Mappers;

/// <summary>
/// Mapping profile for ConditionComment
/// </summary>
public class ConditionCommentMappingProfile : Profile
{
    public ConditionCommentMappingProfile()
    {
        // Create
        CreateMap<ConditionCommentCreateDto, ConditionComment>();

        // Edit
        CreateMap<ConditionCommentEditDto, ConditionComment>();

        CreateMap<ConditionComment, ConditionCommentEditDto>();
    }
}
