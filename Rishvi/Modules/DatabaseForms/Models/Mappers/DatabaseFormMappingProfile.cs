using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.Models.Mappers;

/// <summary>
/// Mapping profile for DatabaseForm
/// </summary>
public class DatabaseFormMappingProfile : Profile
{
    public DatabaseFormMappingProfile()
    {
        // Edit
        CreateMap<DatabaseFormEditDto, DatabaseForm>();

        CreateMap<DatabaseForm, DatabaseFormEditDto>();

        CreateMap<DatabaseFormImageDto, DatabaseFormImages>();

        CreateMap<DatabaseFormDoNotUseImageDto, DatabaseFormDoNotUseImages>();

        CreateMap<DatabaseFormNotWorkingImageDto, DatabaseFormNotWorkingImages>();

        CreateMap<DatabaseForm, GetDatabaseFormIdDto>();

        CreateMap<DatabaseForm, GetDatabaseFormUserIdStudioIdAndDateDto>()
            .ForMember(x => x.StudioId,
                x => x.MapFrom(y => y.StudioForm.StudioId))
            .ForMember(x => x.Date,
                x => x.MapFrom(y => y.CreatedAt));
    }
}
