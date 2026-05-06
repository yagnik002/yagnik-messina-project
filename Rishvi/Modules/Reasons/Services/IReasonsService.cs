using Rishvi.Modules.Reasons.Models.DTOs;

namespace Rishvi.Modules.Reasons.Services;

/// <summary>
/// Represents a service for Reasons entities.
/// </summary>
public interface IReasonsService
{
    Task<Result> ListAsync(
        ReasonsFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> GetAllReasonsAsync();

    Task<Result> CreateAsync(
        ReasonsCreateDto dto,
        IHeaderDictionary header);

    Task<Result> EditAsync(
        ReasonsEditDto dto);

    Task<Result> DeleteAsync(
        IdsDto dto);

}
