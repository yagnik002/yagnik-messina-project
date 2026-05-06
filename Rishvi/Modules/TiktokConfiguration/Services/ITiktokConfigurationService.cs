using Rishvi.Modules.TiktokConfiguration.Models.DTOs;

namespace Rishvi.Modules.TiktokConfiguration.Services;

/// <summary>
/// Service responsible for managing TiktokConfiguration
/// </summary>
public interface ITiktokConfigurationService
{
    Task<Result> CreateAsync(
        TiktokConfigurationCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateTiktokEbayCategoryMappingAsync(
        List<string> dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTiktokMappingAsync();
    
    Task<Result> EditAsync(
        TiktokConfigurationEditDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetAsync();
    
    Task<Result> GetAllTiktok();
    
    Task<Result> GetAllEbayCategoryAsync();
    
}
