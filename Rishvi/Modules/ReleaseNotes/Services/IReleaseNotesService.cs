using Rishvi.Modules.ReleaseNotes.Models.DTOs;

namespace Rishvi.Modules.ReleaseNotes.Services;

/// <summary>
/// Represents a service for ReleaseNotes entities.
/// </summary>
public interface IReleaseNotesService
{
    Task<Result> ListAsync(
        ReleaseNoteFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> GetAllReleaseNotesAsync();

    Task<Result> CreateAsync(
        ReleaseNoteCreateDto dto,
        IHeaderDictionary header);

    Task<Result> EditAsync(
        ReleaseNoteEditDto dto);

    Task<Result> DeleteAsync(
        IdsDto dto);
}
