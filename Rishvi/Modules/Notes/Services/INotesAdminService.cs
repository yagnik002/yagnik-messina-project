using Rishvi.Modules.Notes.Models.DTOs;

namespace Rishvi.Modules.Notes.Services;

/// <summary>
/// Service for managing notes
/// </summary>
public interface INotesAdminService
{
    Task<Result> ListAsync(
        NotesFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        NotesCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        NotesEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> SearchAsync(
        string search);
}
