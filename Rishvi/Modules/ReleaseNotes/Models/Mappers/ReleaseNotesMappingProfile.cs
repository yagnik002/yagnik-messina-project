using Rishvi.Modules.ReleaseNotes.Models.DTOs;

namespace Rishvi.Modules.ReleaseNotes.Models.Mappers;

public class ReleaseNotesMappingProfile : Profile
{
    public ReleaseNotesMappingProfile()
    {
        CreateMap<ReleaseNoteCreateDto, ReleaseNote>();
        CreateMap<ReleaseNoteEditDto, ReleaseNote>();
        CreateMap<ReleaseNote, ReleaseNoteGetById>();
    }
}
