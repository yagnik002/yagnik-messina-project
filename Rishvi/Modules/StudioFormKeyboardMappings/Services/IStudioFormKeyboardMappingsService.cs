using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Services;

/// <summary>
/// Service responsible for managing studio form keyboard mappings
/// </summary>
public interface IStudioFormKeyboardMappingsService
{
    Task<Result> ListAsync(
        StudioFormKeyboardMappingFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> GetAllStudioFormKeyboardMappingsAsync();
    
    Task<Result> GetAllStudioFormComponentsAsync();

    Task<Result> CreateAsync(
        CreateStudioFormKeyboardMappingRequest dto,
        IHeaderDictionary header);

    Task<Result> EditAsync(
        UpdateStudioFormKeyboardMappingRequest dto);

    Task<Result> DeleteAsync(
        IdsDto dto);
}
