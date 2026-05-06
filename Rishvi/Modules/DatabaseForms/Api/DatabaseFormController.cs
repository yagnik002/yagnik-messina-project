using Microsoft.Extensions.Caching.Memory;

using Rishvi.Modules.DatabaseForms.Data.Permissions;
using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.DatabaseForms.Services;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.Modules.DatabaseForms.Api;

[Route("api/database-forms")]
public partial class DatabaseFormsController : BaseController
{
    private readonly IDatabaseFormService _databaseFormService;
    private readonly IRecurringCronJobsService _recurringCronJobsService;
    private readonly IWebHostEnvironment _environment;
    private readonly IMemoryCache _memoryCache;

    public DatabaseFormsController(
        IDatabaseFormService databaseFormService,
        IRecurringCronJobsService recurringCronJobsService,
        IWebHostEnvironment environment,
        IMemoryCache memoryCache)
    {
        _databaseFormService = databaseFormService;
        _recurringCronJobsService = recurringCronJobsService;
        _environment = environment;
        _memoryCache = memoryCache;
    }

    /// <summary>
    /// Get the database form group by.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpGet("get-database-form-group-by")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> GetStudioFormGroupByAsync(
        [FromQuery] DatabaseFormGroupByFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .GetDatabaseFormGroupByAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Get the tags by studio.
    /// </summary>
    /// <param name="studioid"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet("get-tags-by-stuido")]
    public async Task<IActionResult> GetTagsByStudio(
        Guid studioid,
        DateTime date)
    {
        return Result(
            await _databaseFormService
                .GetTagsByStudio(studioid, date));
    }

    /// <summary>
    /// Update the tags for database form.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("update-tags-for-db-form")]
    [AuthorizeApiAdminUser]
    public async Task<IActionResult> UpdateTagsForDbForms(
        [FromBody] DatabaseFormTagsDto dto)
    {
        return Result(
            await _databaseFormService
                .UpdateTagsAsync(dto));
    }

    /// <summary>
    /// Start the imaginary generation process.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("start-imaginary-generation-process")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> StartImaginaryGenerationProcess(
        [FromBody] DatabaseFormFilterDto dto)
    {
        BackgroundJob
            .Enqueue(() => _databaseFormService.GenerateImaginaryImages(dto));

        return Result(
            await new Result().SetSuccessAsync());
    }

    /// <summary>
    /// Start the AI generation process.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("start-ai-generation-process")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> StartAIGenerationProcess(
        [FromBody] DatabaseFormFilterDto dto)
    {
        await _databaseFormService
            .StartAIGenerationProcess(dto);

        return Result(
            await new Result().SetSuccessAsync());
    }

    /// <summary>
    /// Start the Image enhancement process.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("start-image-enhancement-process")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> StartImageEnhacementProcess(
        [FromBody] DatabaseFormFilterDto dto)
    {
        await _databaseFormService
            .StartImageEnhancementProcess(dto);

        return Result(
            await new Result().SetSuccessAsync());
    }

    /// <summary>
    /// Delete Image Enhancement set.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("delete-image-enhancement-set")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> DeleteImageEnhacementSet(
        [FromBody] DatabaseFormFilterDto dto)
    {
        await _databaseFormService
            .RemoveImageEnhancement(dto);

        return Result(
            await new Result().SetSuccessAsync());
    }


    /// <summary>
    /// Delete Image enhancement  by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpPost("delete-image-enhancement-id/{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> DeleteImageEnhacementById(
        [FromRoute] Guid id)
    {
        await _databaseFormService
            .RemoveImageEnhancementById(id);

        return Result(
            await new Result().SetSuccessAsync());
    }


    /// <summary>
    /// Start the Image enhancement process by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpPost("start-image-enhancement-process-id/{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> StartImageEnhancementProcessById(
        [FromRoute] Guid id)
    {
        await _databaseFormService
            .StartImageEnhancementProcessById(id);

        return Result(
            await new Result().SetSuccessAsync());
    }


    /// <summary>
    /// Start the AI generation process by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpPost("start-ai-generation-process-id/{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> StartAIGenerationProcessForDatabaseForm(
        [FromRoute] Guid id)
    {
        await _databaseFormService
            .StartAIGenerationProcessById(id, true);

        return Result(
            await new Result().SetSuccessAsync());
    }

    /// <summary>
    /// Update all AI data.
    /// </summary>
    /// <returns></returns>
    [HttpPost("update-all-ai-data")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> UpdateAllaidata()
    {
        await _databaseFormService
            .UpdateAllAiData();

        return Result(
            await new Result().SetSuccessAsync());
    }

    /// <summary>
    /// Get the list of database forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] DatabaseFormFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Get the database form by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(
            await _databaseFormService
                .ByIdAsync(id));
    }

    /// <summary>
    /// Get the previous and next database forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpGet("get-previous-next-database-forms")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> GetPreviousNextDatabaseForms(
        [FromQuery] DatabaseFormFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .GetPreviousNextDatabaseForms(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Fetch data from the studio.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("fetch-data-from-studio")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Create])]
    public IActionResult FetchDataFromStudio()
    {
        return Result(
            _databaseFormService
                .FetchDataFromStudio(HttpContext.Request.Headers));
    }

    /// <summary>
    /// Create a new database form.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] DatabaseFormEditDto dto)
    {
        return Result(
            await _databaseFormService
                .EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Create a new database form.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(
            await _databaseFormService
            .DeleteAsync(dto));
    }

    /// <summary>
    /// Add images to the database form.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("add-images")]
    public async Task<IActionResult> AddDatabaseFormImageAsync([FromBody] DatabaseFormImageDto dto)
    {
        return Result(
            await _databaseFormService
                .AddDatabaseFormImageAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Create an imagery addition.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    [HttpPost, Route("imagery-addition")]
    public async Task<IActionResult> CreateImageryAddition([FromBody] DatabaseFormImageDto dto, [FromQuery] string from)
    {
        return Result(
            await _databaseFormService
                .CreateImageryAddition(dto, HttpContext.Request.Headers, from));
    }

    /// <summary>
    /// Mark the database form image as "do not use".
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("do-not-use-images")]
    public async Task<IActionResult> DoNotUseDatabaseFormImageAsync([FromBody] DatabaseFormDoNotUseImageDto dto)
    {
        return Result(
            await _databaseFormService
                .DoNotUseDatabaseFormImageAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Get the images for a specific database form.
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    [HttpGet, Route("get-images/{databaseFormId:Guid}")]
    public async Task<IActionResult> GetDatabaseFormImageAsync(Guid databaseFormId)
    {
        var result = _memoryCache.Get<Result>($"Images_{databaseFormId}");

        if (result == null)
        {
            result = await _databaseFormService
                .GetDatabaseFormImageAsync(databaseFormId);

            _memoryCache.Set($"Images_{databaseFormId}", result, TimeSpan.FromMinutes(10));
        }
        return Result(result);
    }

    /// <summary>
    /// Get the assigned images for a specific database form.
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    [HttpGet, Route("get-assigned-images/{databaseFormId:Guid}")]
    public async Task<IActionResult> GetAssignedDatabaseFormImageAsync(Guid databaseFormId)
    {
        return Result(
            await _databaseFormService
                .GetAssignedDatabaseImageAsnyc(databaseFormId));
    }

    /// <summary>
    /// Get the images for review for a specific database form.
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    [HttpGet, Route("get-images-review/{databaseFormId:Guid}")]
    public async Task<IActionResult> GetDatabaseFormImageForReview(Guid databaseFormId)
    {
        return Result(
            await _databaseFormService
                .GetDatabaseFormImageForReview(databaseFormId));
    }

    /// <summary>
    /// Get the image files.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("get-image-files")]
    public async Task<IActionResult> GetImageFiles()
    {
        return Result(
            await _databaseFormService
                .GetImageFiles());
    }

    /// <summary>
    /// Delete images from the database form.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    [HttpPost, Route("delete-images")]
    public async Task<IActionResult> DeleteImages(
        [FromBody] IdsDto dto,
        [FromQuery] string from)
    {
        return Result(
            await _databaseFormService
                .DeleteImagesAsync(dto, from));
    }

    /// <summary>
    /// Delete all images by database studio ID.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("delete-images-byDBStudio-id")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.DeleteAllImages])]
    public async Task<IActionResult> DeleteAllImagesByStudioId([FromBody] IdsDto dto)
    {
        return Result(
            await _databaseFormService
                .DeleteAllImagesByDatabaseStudioIdAsync(dto));
    }

    /// <summary>
    /// Delete all images by studio ID.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("delete-images-by-studio-id")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.DeleteAllImages])]
    public async Task<IActionResult> DeleteAllImagesByStudioIdAsync([FromBody] DatabaseFormFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .DeleteAllImagesByStudioIdAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Export the database from the group list.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet, Route("export-database-from-by-group-list/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Export])]
    public async Task<IActionResult> ExportDatabaseFromByGrouplist(
        Guid userId,
        Guid studioId,
        string date)
    {
        return Result(
            await _databaseFormService
                .ExportDatabaseFromByGrouplistAsync(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Import the CSV file into FTP.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="studioName"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet, Route("import-database-csv-file-into-ftp/{userId:Guid}/{studioId:Guid}/{studioName}/{date}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Import])]
    public async Task<IActionResult> ImportCSVFileIntoFtp(
        Guid userId,
        Guid studioId,
        string studioName,
        string date)
    {
        return Result(
            await _databaseFormService
                .ImportCSVFileIntoFtpAsync(userId, studioId, date, studioName, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Recover the database forms list.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Recover])]
    [HttpGet, Route("recover-database-forms-list/{userId:Guid}/{studioId:Guid}/{date}")]
    public async Task<IActionResult> RecoverDatabaseFormsListAsync(Guid userId, Guid studioId, string date)
    {
        return Result(
            await _databaseFormService
                .RecoverDatabaseFormsListAsync(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Delete the database forms group list.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet, Route("delete-database-forms-group-list/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Delete])]
    public async Task<IActionResult> DeleteDatabaseFormsGroupListAsync(Guid userId, Guid studioId, string date)
    {
        return Result(
            await _databaseFormService
                .DeleteDatabaseFormsGroupListAsync(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Remove background images.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet, Route("remove-background-images/{userId:Guid}/{studioId:Guid}/{date}")]
    public async Task<IActionResult> RemoveBackGroundImages(Guid userId, Guid studioId, string date)
    {
        return Result(
            await _databaseFormService
                .RemoveBackGroundImages(userId, studioId, date));
    }

    /// <summary>
    /// Remove imagery additions images.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("remove-imagery-additions-images")]
    public async Task<IActionResult> RemoveImageryAdditionsImages([FromBody] DatabaseFormFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .RemoveImageryAdditionsImages(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Remove imagery additions images by ID.
    /// </summary>
    /// <param name="DatabaseFormId"></param>
    /// <returns></returns>
    [HttpGet, Route("remove-imagery-additions-images-by-id/{databaseFormId:Guid}")]
    public async Task<IActionResult> RemoveImageryAdditionsImagesById(Guid DatabaseFormId)
    {
        return Result(
            await _databaseFormService
                .RemoveImageryAdditionsImagesById(DatabaseFormId));
    }

    /// <summary>
    /// Remove background images by folder name and file name.
    /// </summary>
    /// <param name="folderName"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    [HttpGet, Route("remove-background-singel-images/{folderName}/{fileName}")]
    public async Task<IActionResult> RemoveBackGroundSingelImage(string folderName, string fileName)
    {
        return Result(
            await _databaseFormService
                .RemoveBackGroundSingelImage(folderName, fileName));
    }

    /// <summary>
    /// Remove background images by database form ID.
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    [HttpGet, Route("remove-background-images-by-id/{databaseFormId:Guid}")]
    public async Task<IActionResult> RemoveBackGroundImagesByDatabaseFormId(Guid databaseFormId)
    {
        return Result(
            await _databaseFormService
                .RemoveBackGroundImagesById(databaseFormId));
    }

    /// <summary>
    /// Remove background images by file name.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    [HttpPost, Route("remove-background-with-images-name")]
    public async Task<IActionResult> RemoveBackGroundImagesByFileName([FromBody] RemoveBackgroundFileNameDto obj)
    {
        return Result(
            await _databaseFormService
                .RemoveBackGroundImagesByFileName(obj.AssignedId, obj.fileName));
    }

    /// <summary>
    /// Get the database form by ID for review.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("by-id-for-review/{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> ByIdForReview(Guid id)
    {
        return Result(
            await _databaseFormService
                .ByIdForReviewAsync(id));
    }

    /// <summary>
    /// Ebay Pricing
    /// </summary>
    /// <param name="brandId"></param>
    /// <param name="genderId"></param>
    /// <param name="ebayCategoryId"></param>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    [HttpGet("ebay-pricing/{brandId:Guid}/{genderId:Guid}/{ebayCategoryId:Guid}/{databaseFormId:Guid}")]
    public async Task<IActionResult> EbayPricing(Guid brandId, Guid genderId, Guid ebayCategoryId, Guid databaseFormId)
    {
        var ebayPricing = await _databaseFormService
            .GetEbayPricing(brandId, genderId, ebayCategoryId, databaseFormId);

        var result = await new Result()
            .SetDataAsync(ebayPricing);

        return Result(result);
    }

    /// <summary>
    /// Review the database form.
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    [HttpPost("review-database-form")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> ReviewDatabaseForm([FromBody] ReviewDateDto obj)
    {
        return Result(
            await _databaseFormService
                .ReviewDatabaseFormAsync(obj, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Resize the database form image.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("resize-images")]
    public async Task<IActionResult> resizeDatabaseFormImageAsync([FromBody] DatabaseFormDoNotUseImageDto dto)
    {
        return Result(
            await _databaseFormService
                .resizeDatabaseFormImageAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Get the sure sizing.
    /// </summary>
    /// <param name="gender"></param>
    /// <param name="ebayCategoryId"></param>
    /// <param name="size"></param>
    /// <param name="databaseformId"></param>
    /// <returns></returns>
    [HttpGet, Route("get-sure-sizing/{gender}/{ebayCategoryId}/{size}/{databaseformId}")]
    public async Task<IActionResult> GetSureSizing(string gender, string ebayCategoryId, string size, string databaseformId)
    {
        return Result(
            await _databaseFormService
                .GetSureSizing(gender, ebayCategoryId, size, databaseformId));
    }

    /// <summary>
    /// Get size suggestions based on the provided SizeSuggestionDto.
    /// </summary>
    /// <param name="sizeSuggestionDto"></param>
    /// <returns></returns>
    [HttpPost, Route("get-size-suggestions")]
    public async Task<IActionResult> GetSizeSuggestions([FromBody] SizeSuggestionDto sizeSuggestionDto)
    {
        return Result(
            await _databaseFormService
                .GetSizeSuggestions(sizeSuggestionDto));
    }

    /// <summary>
    /// Auto-assign images to a database form.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet("auto-assign-images/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> AutoAssignImage(Guid userId, Guid studioId, string date)
    {
        return Result(
            await _databaseFormService
                .AutoAssignImage(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Fetch data from the studio form using a cron job.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("fetch-data-from-studio-from-cron")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> FetchStudioFromdataCron()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync(
                        "FetchDataFromStudioForm",
                        "Fetch Data From StudioForm",
                        HttpContext.Request.Headers));
        }
        else
        {
            return Result(
                _databaseFormService
                    .FetchDataFromStudio(null));
        }
    }

    /// <summary>
    /// Update the AiStetic data.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("update-aistetic")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> UpdateAiStetic()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync(
                        "AiSteticSync",
                        "Sync AiStetic Data",
                        HttpContext.Request.Headers));
        }
        else
        {
            return Result(
                await _databaseFormService
                    .UpdateAIstetic());
        }
    }

    /// <summary>
    /// Remove all background images.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("remove-all-background-images-cron")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> RemoveAllBackGroundImages()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync(
                        "RemoveAllStudioBackgroudImage",
                        "Remove All Studio BackgroudImage",
                        HttpContext.Request.Headers));
        }
        else
        {
            return Result(
                _databaseFormService
                    .RemoveAllBackGroundImages());
        }
    }

    /// <summary>
    /// Progress the async operation.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("progress-async")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ProgressAsync()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync(
                        "ProgressAsync",
                        "Progress Async",
                        HttpContext.Request.Headers));
        }
        else
        {
            return Result(
                _databaseFormService
                    .ProgressAsync());
        }
    }

    /// <summary>
    /// Get the progress bar by folder name.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet, Route("progressbar-by-foldername-async/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> ProgressBarByFolderNameAsync(Guid userId, Guid studioId, string date)
    {
        var result = _memoryCache.Get<Result>($"PROGRESS_{userId}_{studioId}_{date}");

        if (result == null)
        {
            result = await _databaseFormService
                .ProgressBarByFolderNameAsync(userId, studioId, date);

            _memoryCache.Set($"PROGRESS_{userId}_{studioId}_{date}", result, TimeSpan.FromMinutes(10));
        }
        return Result(result);
    }

    /// <summary>
    /// Get the progress bar for AI images.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("progressbar-for-aiimages")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> ProgressBarForAIImages([FromBody] DatabaseFormFilterDto dto)
    {
        var result = await _databaseFormService
            .ProgressBarForAIImages(dto);

        return Result(result);
    }
    
    /// <summary>
    /// Get the progress bar for image enhancements.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("progressbar-for-image-enhancements")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.List])]
    public async Task<IActionResult> ProgressBarForImageEnhancements(
        [FromBody] DatabaseFormFilterDto dto)
    {
        var result = await _databaseFormService
            .ProgressBarForImageEnhancements(dto);

        return Result(result);
    }

    /// <summary>
    /// Assign all database form images.
    /// </summary>
    /// <returns></returns>
    [HttpGet, Route("assign-all-database-form-images-cron")]
    [AuthorizeApiAdminUser()]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> AllAutoAssignImages()
    {
        if (_environment.IsProduction())
        {
            return Result(
                await _recurringCronJobsService
                    .CreateIfNotExistsAsync(
                        "AssignAllDatabaseFormImages",
                        "Assign All DatabaseForm Images",
                        HttpContext.Request.Headers));
        }
        else
        {
            return Result(
                _databaseFormService
                    .AssignAllDatabaseFormImages(null));
        }
    }

    /// <summary>
    /// Resize the assigned images.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    [HttpPost, Route("resize-assigned-images")]
    public async Task<IActionResult> resizeAssginedImageAsync([FromBody] ResizeAssignedImageDto dto, [FromQuery] string from)
    {
        return Result(
            await _databaseFormService
                .resizeAssginedImageAsync(dto, HttpContext.Request.Headers, from));
    }

    /// <summary>
    /// Update the database form price.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut, Route("update-database-form-price")]
    public async Task<IActionResult> UpdateDatabaseFormPrice([FromBody] DatabaseFormPriceDto dto)
    {
        return Result(
            await _databaseFormService
                .UpdateDatabaseFormPriceAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Get the not working images.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpGet, Route("get-not-working-images")]
    public async Task<IActionResult> GetNotWorkingImagesAsync([FromQuery] DatabaseFormNotWorkingImageFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .GetNotWorkingImagesAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Update the database form not working image.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("Update-image-not-working")]
    public async Task<IActionResult> UpdateDatabaseFormNotWorkingImageAsync([FromBody] DatabaseFormNotWorkingImageDto dto)
    {
        return Result(
            await _databaseFormService
                .UpdateDatabaseFormNotWorkingImageAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Add a new image for the database form not working.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("add-image-not-working")]
    public async Task<IActionResult> AddDatabaseFormNotWorkingImageAsync([FromBody] DatabaseFormNotWorkingImageDto dto)
    {
        return Result(
            await _databaseFormService
                .AddDatabaseFormNotWorkingImageAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Crop the image.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    [HttpPost, Route("crop-image")]
    public async Task<IActionResult> cropImageAsync([FromBody] CropImageDto dto, [FromQuery] string from)
    {
        return Result(
            await _databaseFormService
                .cropImageAsync(dto, HttpContext.Request.Headers, from));
    }

    /// <summary>
    /// Get the archive database forms group list.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="isArchive"></param>
    /// <returns></returns>
    [HttpGet, Route("archive-database-form-group-list/{userId:Guid}/{studioId:Guid}/{date}/{isArchive}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Archive])]
    public async Task<IActionResult> ArchiveDatabaseFormsGroupList(Guid userId, Guid studioId, string date, bool isArchive)
    {
        return Result(
            await _databaseFormService
                .ArchiveDatabaseFormsGroupListAsync(userId, studioId, date, isArchive, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Archive the database forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("archive")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Archive])]
    public async Task<IActionResult> Archive([FromBody] IdsDtoWithFlag dto)
    {
        return Result(
            await _databaseFormService
                .ArchiveAsync(dto));
    }

    /// <summary>
    /// Get the review progress bar.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet, Route("review-progressbar/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> ReviewProgressbar(Guid userId, Guid studioId, string date)
    {
        return Result(
            await _databaseFormService
                .ReviewProgressbar(userId, studioId, date, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Update the image SKU reference.
    /// </summary>
    /// <param name="databaseFormImageId"></param>
    /// <param name="isSkuReference"></param>
    /// <returns></returns>
    [HttpGet, Route("update-image-sku-reference/{databaseFormImageId:Guid}/{isSkuReference:bool}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> UpdateImageSkuReference(Guid databaseFormImageId, bool isSkuReference)
    {
        return Result(
            await _databaseFormService
                .UpdateImageSkuReference(databaseFormImageId, isSkuReference, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Archive multiple database forms group list.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("archive-multiple-database-form-group-list")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Archive])]
    public async Task<IActionResult> MultipleArchiveDatabaseFormsGroupList([FromBody] MultipleActionPerformDto dto)
    {
        return Result(
            await _databaseFormService
                .MultipleArchiveDatabaseFormsGroupListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Delete multiple database forms group list.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("delete-multiple-database-forms-group-list")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Delete])]
    public async Task<IActionResult> MultipleDeleteDatabaseFormsGroupListAsync([FromBody] MultipleActionPerformDto dto)
    {
        return Result(
            await _databaseFormService
                .MultipleDeleteDatabaseFormsGroupListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Delete multiple images from the database form group list.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost, Route("multiple-deleteImages-database-form-group-list")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.DeleteAllImages])]
    public async Task<IActionResult> MultipleDeleteImagesAsync([FromBody] MultipleActionPerformDto dto)
    {
        return Result(
            await _databaseFormService
                .MultipleDeleteImagesAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Get the previous and next database forms based on the provided ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("get-previous-next-id-database-forms/{id:Guid}")]
    public async Task<IActionResult> GetPreviousNextDatabaseFormsBasedOnId(Guid id)
    {
        var result = _memoryCache.Get<Result>($"PREVIOUS_NEXT_{id}");
        if (result == null)
        {
            result = await _databaseFormService
                .GetPreviousNextDatabaseFormsBasedOnId(id, HttpContext.Request.Headers);

            _memoryCache.Set($"PREVIOUS_NEXT_{id}", result, TimeSpan.FromMinutes(10));
        }
        return Result(result);
    }

    /// <summary>
    /// Get the thumbnail images file name based on the provided ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("get-thumbnail-images-file-name/{id:Guid}")]
    public async Task<IActionResult> GetThumbnailImagesFileName(Guid id)
    {
        var result = _memoryCache.Get<Result>($"ThumbImages_{id}");

        if (result == null)
        {
            result = await _databaseFormService
                .GetThumbnailImagesFileName(id);

            _memoryCache.Set($"ThumbImages_{id}", result, TimeSpan.FromMinutes(10));
        }

        return Result(result);
    }

    /// <summary>
    /// Update the price of a database form.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="price"></param>
    /// <returns></returns>
    [HttpPost("update-price")]
    [AuthorizeApiAdminUser]
    public async Task<IActionResult> UpdatePriceAsync(Guid id, decimal price)
    {
        return Result(
            await _databaseFormService
                .UpdatePriceAsync(id, price));
    }

    /// <summary>
    /// Get the database form ID by SKU.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    [HttpGet("get-database-form-id-by-sku/{sku}")]
    public async Task<IActionResult> GetDatabaseFormIdBySkuAsync(string sku)
    {
        return Result(
            await _databaseFormService
                .GetDatabaseFormIdBySkuAsync(sku));
    }

    /// <summary>
    /// Get the database form ID by Aistetic Id.
    /// </summary>
    /// <param name="aisteticId"></param>
    /// <returns></returns>
    [HttpGet("get-database-form-id-by-aistetic-id/{aisteticId}")]
    public async Task<IActionResult> GetDatabaseFormIdByAisteticIdAsync(string aisteticId)
    {
        return Result(
            await _databaseFormService
                .GetDatabaseFormIdByAisteticIdAsync(aisteticId));
    }

    /// <summary>
    /// Get the database form user ID, studio ID, and date by SKU.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    [HttpGet("get-database-form-user-studio-and-date-by-sku/{sku}")]
    public async Task<IActionResult> GetDatabaseFormUserIdStudioIdAndDateBySkuAsync(string sku)
    {
        return Result(
            await _databaseFormService
                .GetDatabaseFormUserIdStudioIdAndDateBySkuAsync(sku));
    }

    /// <summary>
    /// Get the count of original and edited images.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    [HttpGet("get-original-and-edited-images-count")]
    [AuthorizeApiAdminUser]
    public async Task<IActionResult> ImagesCountsAsync(Guid userId, Guid studioId, string date)
    {
        return Result(
            await _databaseFormService
                .ImagesCountsAsync(userId, studioId, date));
    }

    /// <summary>
    /// Remove all AI data.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("remove-all-ai-data")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> RemoveAllAiData([FromBody] DatabaseFormFilterDto dto)
    {
        return Result(
            await _databaseFormService
                .RemoveAllAiData(dto, HttpContext.Request.Headers));
    }
}
