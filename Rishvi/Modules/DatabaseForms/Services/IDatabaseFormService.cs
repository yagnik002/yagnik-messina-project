using Hangfire.Server;

using Rishvi.Modules.Dashboard.Models.DTOs;
using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;

namespace Rishvi.Modules.DatabaseForms.Services;

/// <summary>
/// Interface for managing database forms.
/// </summary>
public partial interface IDatabaseFormService
{
    Task<Result> GetDatabaseFormGroupByAsync(
        DatabaseFormGroupByFilterDto dto,
        IHeaderDictionary header);

    Task<Result> GetTagsByStudio(
        Guid studioid,
        DateTime date);

    Task<Result> TVScreen(
        TVScreenDto dto);

    Task<Result> ListAsync(
        DatabaseFormFilterDto dto,
        IHeaderDictionary header);

    Task<Result> GetPreviousNextDatabaseForms(
        DatabaseFormFilterDto dto,
        IHeaderDictionary header);

    Result FetchDataFromStudio(
        IHeaderDictionary header);

    Task<Result> DeleteAsync(
        IdsDto dto);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> EditAsync(
        DatabaseFormEditDto dto,
        IHeaderDictionary header);

    Task<Result> UpdateTagsAsync(
        DatabaseFormTagsDto dto);

    Task<Result> AddDatabaseFormImageAsync(
        DatabaseFormImageDto dto,
        IHeaderDictionary header);

    Task<Result> DoNotUseDatabaseFormImageAsync(
        DatabaseFormDoNotUseImageDto dto,
        IHeaderDictionary header);

    Task<Result> resizeDatabaseFormImageAsync(
        DatabaseFormDoNotUseImageDto dto,
        IHeaderDictionary header);

    Task<Result> resizeAssginedImageAsync(
        ResizeAssignedImageDto dto,
        IHeaderDictionary header,
        string from);

    Task<Result> GetDatabaseFormImageAsync(
        Guid databaseFormId);

    Task<Result> GetImageFiles();

    Task<Result> DeleteImagesAsync(
        IdsDto dto,
        string from);

    Task<Result> DeleteAllImagesByDatabaseStudioIdAsync(
        IdsDto dto);

    Task<Result> DeleteAllImagesByStudioIdAsync(
        DatabaseFormFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ExportDatabaseFromByGrouplistAsync(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header);

    Task<Result> ImportCSVFileIntoFtpAsync(
        Guid userId,
        Guid studioId,
        string date,
        string studioName,
        IHeaderDictionary header);

    Task<Result> RecoverDatabaseFormsListAsync(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header);

    Task<Result> DeleteDatabaseFormsGroupListAsync(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header);

    Task<Result> RemoveBackGroundImages(
        Guid userId,
        Guid studioId,
        string date);

    Task<Result> RemoveImageryAdditionsImages(
        DatabaseFormFilterDto dto,
        IHeaderDictionary header);

    Task<Result> RemoveImageryAdditionsImagesById(
        Guid DatabaseFormId);

    Task<Result> RemoveBackGroundSingelImage(
        string folderName,
        string fileName);

    Result RemoveAllBackGroundImages();

    Task<Result> ProgressAsync();

    Task<Result> ProgressBarByFolderNameAsync(
        Guid userId,
        Guid studioId,
        string date);

    Task<Result> ProgressBarForAIImages(
        DatabaseFormFilterDto dto);
    
    Task<Result> ProgressBarForImageEnhancements(
        DatabaseFormFilterDto dto);

    Task<Result> RemoveBackGroundImagesById(
        Guid databaseFormId);

    Task<Result> ByIdForReviewAsync(
        Guid id);

    Task<Result> ReviewDatabaseFormAsync(
        ReviewDateDto dto,
        IHeaderDictionary header);

    Task<Result> AutoAssignImage(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header);

    Task<Result> AssignAllDatabaseFormImages(
        PerformContext performContext);


    Task<Result> UpdateDatabaseFormPriceAsync(
        DatabaseFormPriceDto dto,
        IHeaderDictionary header);

    Task<Result> UpdateDatabaseFormNotWorkingImageAsync(
        DatabaseFormNotWorkingImageDto dto,
        IHeaderDictionary header);

    Task<Result> AddDatabaseFormNotWorkingImageAsync(
        DatabaseFormNotWorkingImageDto dto,
        IHeaderDictionary header);

    Task<Result> GetNotWorkingImagesAsync(
        DatabaseFormNotWorkingImageFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ArchiveAsync(
        IdsDtoWithFlag dto);

    Task<Result> ArchiveDatabaseFormsGroupListAsync(
        Guid userId,
        Guid studioId,
        string date,
        bool isArchive,
        IHeaderDictionary header);

    Task<Result> cropImageAsync(
        CropImageDto dto,
        IHeaderDictionary header,
        string from);

    Task<Result> ReviewProgressbar(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header);

    Task<Result> UpdateImageSkuReference(
        Guid databaseImageId,
        bool isSkuReference,
        IHeaderDictionary header);

    Task<Result> RemoveBackGroundImagesByFileName(
        Guid assignedId,
        string fileName);

    Task<Result> MultipleArchiveDatabaseFormsGroupListAsync(
        MultipleActionPerformDto dto,
        IHeaderDictionary header);

    Task<Result> MultipleDeleteDatabaseFormsGroupListAsync(
        MultipleActionPerformDto dto,
        IHeaderDictionary header);

    Task<Result> MultipleDeleteImagesAsync(
        MultipleActionPerformDto dto,
        IHeaderDictionary header);


    Task<Result> CreateImageryAddition(
        DatabaseFormImageDto dto,
        IHeaderDictionary header,
        string from);

    Task<Result> GetPreviousNextDatabaseFormsBasedOnId(
        Guid id,
        IHeaderDictionary header);

    Task<Result> GetThumbnailImagesFileName(
        Guid id);

    Task<Result> GenerateImaginaryImages(
        DatabaseFormFilterDto dto);

    Task<Result> GetDatabaseFormImageForReview(
        Guid databaseFormId);

    Task<Result> UpdatePriceAsync(
        Guid id,
        decimal price);

    Task<Result> GetSizeSuggestions(
        SizeSuggestionDto sizeSuggestionDto);

    Task<Result> GetSureSizing(
        string genderId,
        string ebayCategory,
        string sizeId,
        string databaseFormId);

    Task<EbayPricingDto> GetEbayPricing(
        Guid? brandId,
        Guid? genderId,
        Guid? ebayCategoryId,
        Guid databaseFormId);

    Task<Result> GetDatabaseFormUserIdStudioIdAndDateBySkuAsync(
        string sku);

    Task<Result> GetDatabaseFormIdBySkuAsync(
        string sku);

    Task<Result> GetDatabaseFormIdByAisteticIdAsync(
        string aisteticId);

    Task<Result> UpdateAIstetic();

    Task<Result> GetAssignedDatabaseImageAsnyc(
        Guid databaseFormId);

    Task<Result> StartAIGenerationProcess(
        DatabaseFormFilterDto dto);

    Task<Result> StartAIGenerationProcessById(
        Guid id,
        bool priortyQueue = false);

    Task<Result> ImagesCountsAsync(
        Guid userId,
        Guid studioId, string date);

    Task UpdateAllAiData();

    Task<Result> RemoveAllAiData(
        DatabaseFormFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ProcessAnnotatedImage(Guid databaseFormId);

    Task<Result> StartImageEnhancementProcess(DatabaseFormFilterDto dto);

    Task<Result> StartImageEnhancementProcessById(Guid id);

    Task<Result> RemoveImageEnhancementById(Guid id);

    Task<Result> RemoveImageEnhancement(DatabaseFormFilterDto dto);
}
