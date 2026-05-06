using Rishvi.Modules.Notes.Models.DTOs;

namespace Rishvi.Modules.Notes.Models.Mappers;

/// <summary>
/// Mapping profile for Notes.
/// </summary>
public class NotesMappingProfile : Profile
{
    public NotesMappingProfile()
    {
        // Create
        CreateMap<NotesCreateDto, Notes>();

        // Edit
        CreateMap<NotesEditDto, Notes>();

        CreateMap<Notes, NotesEditDto>();
    }
}
