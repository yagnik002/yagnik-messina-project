using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Core.Validators;
using Rishvi.Modules.ImageProcessingModels.CacheManagers;
using Rishvi.Modules.ImageProcessingModels.Filters;
using Rishvi.Modules.ImageProcessingModels.ListOrders;
using Rishvi.Modules.ImageProcessingModels.Models;
using Rishvi.Modules.ImageProcessingModels.Models.DTOs;
using Rishvi.Modules.ImageProcessingModels.Validators;
using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingModels.Services;

public class ImageProcessingModelsService(
    IRepository<ImageProcessingModel> repository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAdminUserService adminUserService,
    CreateImageProcessingModelRequestValidator createImageProcessingModelRequestValidator,
    EditImageProcessingModelRequestValidator editImageProcessingModelRequestValidator,
    DeleteImageProcessingModelRequestValidator deleteImageProcessingModelRequestValidator,
    ILogger<ImageProcessingModelsService> logger,
    IdsDtoValidator idsDtoValidator)
    : IImageProcessingModelsService
{
    /// <summary>
    /// Lists all image processing models
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        FilterImageProcessingModelsRequest dto,
        IHeaderDictionary header)
    {
        var loggedInUserId = DeserializeToken
            .GetLoggedInUserId(header);

        var isAdministrator = await adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = repository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ListImageProcessingModelResponse()
            {
                Id = t.Id,
                Name = t.Name,
                Path = t.Path,
                GuidanceScale = t.GuidanceScale,
                SafetyTolerance = t.SafetyTolerance,
                Description = t.Description,
                IsActive = t.IsActive,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ImageProcessingModelsFilter(query, dto)
            .FilteredQuery();

        query = new ImageProcessingModelsListOrder(query, dto)
            .OrderByQuery();

        var result = new Result()
            .SetPaging(dto, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return result;
    }

    /// <summary>
    /// Get image processing model by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            logger.LogWarning("Image Processing Model with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.ImageProcessingModels_Get_NotFound);
        }

        var imageProcessingModelByIdResponse = mapper.Map<GetImageProcessingModelByIdResponse>(entity);

        return new Result()
            .SetData(imageProcessingModelByIdResponse);
    }

    /// <summary>
    /// Get all image processing models
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllImageProcessingModelsAsync()
    {
        var reasons = await repository
            .AsNoTracking()
            .Select(t => new GetImageProcessingModelsForDropDownResponse()
            {
                Id = t.Id,
                Name = t.Name,
            })
            .ToListAsync();

        var result = new Result()
            .SetData(reasons);

        return result;
    }

    /// <summary>
    /// Creates a new image processing model
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        CreateImageProcessingModelRequest dto,
        IHeaderDictionary header)
    {
        var result = await createImageProcessingModelRequestValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            logger.LogWarning("Validation failed for creating Image Processing Model with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = mapper.Map<ImageProcessingModel>(dto);
        entity.IsActive = true;
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await repository
            .AddAsync(entity);

        await unitOfWork
            .CommitAsync();

        result
            .SetId(entity.Id);

        result
            .SetSuccess(Messages.ImageProcessingModels_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing image processing model
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(EditImageProcessingModelRequest dto)
    {
        var result = await editImageProcessingModelRequestValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            logger.LogWarning("Validation failed for editing ImageProcessingModel with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = await repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity is null)
        {
            logger.LogWarning("Image Processing Model with ID {Id} not found", dto.Id);

            return await new Result()
                .SetErrorAsync(Messages.ImageProcessingModels_Get_NotFound);
        }

        mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.Now;

        await repository
            .UpdateAsync(entity);

        await unitOfWork
            .CommitAsync();

        result
            .SetId(entity.Id);

        result
            .SetSuccess(Messages.ImageProcessingModels_Edit_Success);

        return result;
    }

    /// <summary>
    /// Deletes image processing models
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        var result = await idsDtoValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            logger.LogWarning(
                "Validation failed for deleting Image Processing Model with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        foreach (var id in dto.Ids)
        {
            await repository
                .DeleteAsync(id);
        }

        await unitOfWork
            .CommitAsync();

        ClearCache();

        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return new Result()
            .SetData(true)
            .SetSuccess(successMessage);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        ImageProcessingModelsCacheManager.ClearCache();
    }
}
