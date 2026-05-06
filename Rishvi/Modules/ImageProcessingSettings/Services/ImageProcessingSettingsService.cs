using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Core.Services;
using Rishvi.Modules.Core.Validators;
using Rishvi.Modules.ImageProcessingModels.Models;
using Rishvi.Modules.ImageProcessingSettings.CacheManagers;
using Rishvi.Modules.ImageProcessingSettings.Filters;
using Rishvi.Modules.ImageProcessingSettings.ListOrders;
using Rishvi.Modules.ImageProcessingSettings.Models;
using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;
using Rishvi.Modules.ImageProcessingSettings.Validators;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.ImageProcessingSettings.Services;

public class ImageProcessingSettingsService(
    IRepository<ImageProcessingSetting> repository,
    IRepository<ImageProcessingModel> imageEnhancerModelRepository,
    IRepository<LookUp> lookupRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAdminUserService adminUserService,
    IAwsS3Service awsS3Service,
    CreateImageProcessingSettingRequestValidator createImageProcessingSettingRequestValidator,
    EditImageProcessingSettingRequestValidator editImageProcessingSettingRequestValidator,
    DeleteImageProcessingSettingRequestValidator deleteImageProcessingSettingRequestValidator,
    ILogger<ImageProcessingSettingsService> logger,
    IdsDtoValidator idsDtoValidator)
    : IImageProcessingSettingsService
{
    /// <summary>
    /// Lists all image processing settings
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        FilterImageProcessingSettingsRequest dto,
        IHeaderDictionary header)
    {
        var loggedInUserId = DeserializeToken
            .GetLoggedInUserId(header);

        var isAdministrator = await adminUserService
            .Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = repository
            .AsNoTracking()
            .Include(i => i.ImageProcessingModel)
            .Include(i => i.Category)
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ListImageProcessingSettingsResponse()
            {
                Id = t.Id,

                ImageType = t.ImageType,

                ImageNumber = t.ImageNumber,
                ImageName = t.ImageName,

                ImageProcessingModelId = t.ImageProcessingModelId,
                ImageProcessingModelName = t.ImageProcessingModel.Name,

                CategoryId = t.CategoryId,
                CategoryName = t.Category != null ? t.Category.BrandName : null,

                Description = t.Description,

                ShouldEnhance = t.ShouldEnhance,
                OperationType = t.OperationType,

                ImageNumberToReplaceWith = t.ImageNumberToReplaceWith,

                SourceImageType = t.SourceImageType,

                Prompt = t.Prompt,
                PromptPath = t.PromptPath,

                IsActive = t.IsActive,

                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ImageProcessingSettingsFilter(query, dto)
            .FilteredQuery();

        query = new ImageProcessingSettingsListOrder(query, dto)
            .OrderByQuery();

        var result = new Result()
            .SetPaging(dto, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return result;
    }

    /// <summary>
    /// Get image processing setting by id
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
            logger.LogWarning("Image processing setting with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.ImageProcessingSettings_Get_NotFound);
        }

        var imageProcessingSettingByIdResponse = mapper.Map<GetImageProcessingSettingByIdResponse>(entity);

        return new Result()
            .SetData(imageProcessingSettingByIdResponse);
    }

    /// <summary>
    /// Creates a new image processing setting
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        CreateImageProcessingSettingRequest dto,
        IHeaderDictionary header)
    {
        var result = await createImageProcessingSettingRequestValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            logger.LogWarning("Validation failed for creating Image processing setting with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var isImageEnhancerModelExists = await imageEnhancerModelRepository
            .AsNoTracking()
            .AnyAsync(s => s.Id == dto.ImageProcessingModelId);

        if (!isImageEnhancerModelExists)
        {
            logger.LogWarning("Image processing model does not exist: {ModelId}", dto.ImageProcessingModelId);

            return await new Result()
                .SetErrorAsync(Messages.ImageProcessingSettings_Model_NotFound);
        }

        if (dto.CategoryId is not null)
        {
            var isCategoryExists = await lookupRepository
                .AsNoTracking()
                .AnyAsync(s => s.Id == dto.CategoryId);

            if (!isCategoryExists)
            {
                logger.LogWarning("Category does not exist: {CategoryId}", dto.CategoryId);

                return await new Result()
                    .SetErrorAsync(Messages.ImageProcessingSettings_Category_NotFound);
            }
        }

        var entity = mapper.Map<ImageProcessingSetting>(dto);
        entity.ImageName = $"image-{dto.ImageNumber}";
        entity.IsActive = true;
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        var promptGuid = Guid.NewGuid().ToString();
        var filePath = $"prompts/image-{dto.ImageNumber}-{dto.ImageType.ToString()}-{dto.CategoryId}-{promptGuid}.txt";

        await awsS3Service.UploadTextAsync(filePath, dto.Prompt);

        entity.PromptPath = filePath;

        await repository
            .AddAsync(entity);

        await unitOfWork
            .CommitAsync();

        result
            .SetId(entity.Id);

        result
            .SetSuccess(Messages.ImageProcessingSettings_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing image processing setting
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(EditImageProcessingSettingRequest dto)
    {
        var result = await editImageProcessingSettingRequestValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            logger.LogWarning("Validation failed for editing Size with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }

        var entity = await repository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity is null)
        {
            logger.LogWarning("Image processing setting not found: {Id}", dto.Id);

            return await new Result()
                .SetErrorAsync(Messages.ImageProcessingSettings_Get_NotFound);
        }

        var isImageEnhancerModelExists = await imageEnhancerModelRepository
            .AsNoTracking()
            .AnyAsync(s => s.Id == dto.ImageProcessingModelId);

        if (!isImageEnhancerModelExists)
        {
            logger.LogWarning("Image processing model does not exist: {ModelId}", dto.ImageProcessingModelId);

            return await new Result()
                .SetErrorAsync(Messages.ImageProcessingSettings_Model_NotFound);
        }

        if (dto.CategoryId is not null)
        {
            var isCategoryExists = await lookupRepository
                .AsNoTracking()
                .AnyAsync(s => s.Id == dto.CategoryId);

            if (!isCategoryExists)
            {
                logger.LogWarning("Category does not exist: {CategoryId}", dto.CategoryId);

                return await new Result()
                    .SetErrorAsync(Messages.ImageProcessingSettings_Category_NotFound);
            }
        }

        var isPromptChanged = entity.Prompt != dto.Prompt;

        if (isPromptChanged)
        {
            // Delete old prompt file
            await awsS3Service.DeleteFileAsync(entity.PromptPath);

            // Upload new prompt file
            var promptGuid = Guid.NewGuid().ToString();
            var filePath = $"prompts/image-{entity.ImageNumber}-{dto.ImageType.ToString()}{dto.CategoryId}-{promptGuid}.txt";

            await awsS3Service.UploadTextAsync(filePath, dto.Prompt);
            entity.PromptPath = filePath;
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
            .SetSuccess(Messages.ImageProcessingSettings_Edit_Success);

        return result;
    }

    /// <summary>
    /// Deletes image processing settings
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
                "Validation failed for deleting Image processing settings with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }

        foreach (var id in dto.Ids)
        {
            var entity = await repository
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity != null)
            {
                await awsS3Service.DeleteFileAsync(entity.PromptPath);
                await repository.DeleteAsync(id);
            }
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
        ImageProcessingSettingsCacheManager.ClearCache();
    }
}
