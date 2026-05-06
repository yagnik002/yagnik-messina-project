using Rishvi.Modules.ImageProcessingModels.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingModels.Services;

public interface IImageProcessingModelsService
{
    Task<Result> ListAsync(
        FilterImageProcessingModelsRequest dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> GetAllImageProcessingModelsAsync();

    Task<Result> CreateAsync(
        CreateImageProcessingModelRequest dto,
        IHeaderDictionary header);

    Task<Result> EditAsync(
        EditImageProcessingModelRequest dto);

    Task<Result> DeleteAsync(
        IdsDto dto);
}
