using System.Globalization;

using Rishvi.Modules.Core.Aws;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;

using Rishvi.Modules.DatabaseForms.Filters;
using Rishvi.Modules.DatabaseForms.ListOrders;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;

using Rishvi.Modules.ImageProcessingSettings.Models;
using Rishvi.Modules.LookUps.Models;

using TaskStatus = Rishvi.Modules.DatabaseForms.Models.DTOs.TaskStatus;

namespace Rishvi.Modules.Linnwork.Services;

public class ImageEnhancementService(
    IRepository<DatabaseForm> _databaseFormRepository,
    IRepository<ImageProcessingSetting> _imageProcessingSettingRepository,
    IRepository<DatabaseFormImages> _databaseFormImagesRepository,
    IUnitOfWork _unitOfWork,
    IRepository<LookUp> _lookUpRepository,
    IRepository<ProgressBarDetail> _progressBarRepository,
    AwsS3 _awsStore,
    AwsSettings _awsSettings,
    IRepository<ImageProcessQueue> _imageProcessQueueRepository,
    RemoveBackgroundSettings _removeBackgroundSettings,
    ISystemLogService _systemLogService,
    ILogger<ImageEnhancementService> _logger) : IImageEnhancementService
{
    private const string ModuleName = "ImageEnhancementService";

    /// <summary>
    /// Manually triggered enhancement process (used by Hangfire job).
    /// </summary>
    public async Task<Result> StartImageEnhancementProcess(DatabaseFormFilterDto? dto = null)
    {
        var correlationId = Guid.NewGuid().ToString();
        var result = new Result();

        try
        {
            _logger.LogInformation("{ModuleName}: {CorrelationId} - Started image enhancement @ {Time}",
                ModuleName, correlationId, DateTime.UtcNow);

            await _systemLogService.CreateAsync(new SystemLog
            {
                ModuleName = $"{ModuleName} - Start",
                RequestHeader = correlationId,
                ResponseJson = $"{ModuleName} started at {DateTime.UtcNow}",
                Status = "Start",
                IsError = false
            });
            
            // ✅ 1. Check progress first
            double progress = await ProgressBarByFolderNameAsync(
                dto?.UserId ?? Guid.Empty,
                dto?.StudioId ?? Guid.Empty,
                (dto?.Date ?? DateTime.UtcNow).ToString("yyyy-M-d")
            );

            if (progress < 97)
            {
                var msg = $"Progress for this folder is only {progress:F2}%. Enhancement skipped.";
                _logger.LogInformation("{ModuleName}: {CorrelationId} - {Message}", ModuleName, correlationId, msg);
                return await result.SetSuccessAsync(Messages.ImageEnhancement_Start_SkippedLowProgress);
            }

            // 1️⃣ Filter database forms
            var filter = dto ?? new DatabaseFormFilterDto();
            var query = _databaseFormRepository.AsNoTracking()
                .Include(i => i.StudioForm)
                .Include(i => i.StudioForm.Studio)
                .Where(w => !w.IsDelete && w.IsArchive == filter.IsArchive);

            query = new DatabaseFormFilter(query, filter).FilteredQuery();
            query = new DatabaseFormListOrder(query, filter).OrderByQuery();

            var databaseForms = await query.ToListAsync();

            if (databaseForms.Count == 0)
            {
                _logger.LogInformation("{ModuleName}: {CorrelationId} - No database forms found", ModuleName,
                    correlationId);
                return await result.SetSuccessAsync(Messages.ImageEnhancement_NoRecordsFound);
            }

            // 2️⃣ Load all enhancement settings
            var imageProcessingSettings = await _imageProcessingSettingRepository.AsNoTracking()
                .Include(m => m.ImageProcessingModel)
                .Where(w => w.ShouldEnhance && w.IsActive)
                .ToListAsync();

            if (imageProcessingSettings.Count == 0)
            {
                _logger.LogWarning("{ModuleName}: {CorrelationId} - No image processing settings found", ModuleName,
                    correlationId);
                return await result.SetErrorAsync(Messages.ImageEnhancement_Settings_NotFound);
            }

            // 3️⃣ Iterate through each DatabaseForm
            bool needToSave = false;

            foreach (var item in databaseForms)
            {
                var databaseFormImages = await _databaseFormImagesRepository.AsNoTracking()
                    .Where(m => m.DatabaseFormId == item.Id)
                    .OrderBy(m => m.ImageLink)
                    .ToListAsync();

                // Skip if already enhanced
                if (databaseFormImages.Any(m => m.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage))
                    continue;

                int imageIndex = 0;
                foreach (var image in databaseFormImages)
                {
                    bool added = await SendImageEnhancementRequestToQueue(
                        image.ImageLink,
                        imageProcessingSettings,
                        imageIndex,
                        item,
                        item.CreatedById,
                        priority: 5);

                    if (added)
                    {
                        needToSave = true;
                        _logger.LogInformation(
                            "{ModuleName}: {CorrelationId} - Added image {ImageLink} for enhancement (FormId={FormId})",
                            ModuleName, correlationId, image.ImageLink, item.Id);
                    }

                    imageIndex++;
                }
            }

            if (needToSave)
            {
                await _unitOfWork.CommitAsync();
                await result.SetSuccessAsync(Messages.ImageEnhancement_Start_Success);
            }
            else
            {
                await result.SetSuccessAsync(Messages.ImageEnhancement_Progress_NotFound);
            }

            // 4️⃣ Log completion
            await _systemLogService.CreateAsync(new SystemLog
            {
                ModuleName = $"{ModuleName} - Completed",
                RequestHeader = correlationId,
                ResponseJson =
                    $"{ModuleName} completed @ {DateTime.UtcNow} - Processed {databaseForms.Count} forms",
                Status = "Completed",
                IsError = false
            });

            _logger.LogInformation("{ModuleName}: {CorrelationId} - Completed successfully @ {Time}", ModuleName,
                correlationId, DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "{ModuleName}: {CorrelationId} - Error during image enhancement: {Message}",
                ModuleName, correlationId, ex.Message);

            await _systemLogService.CreateAsync(new SystemLog
            {
                ModuleName = $"{ModuleName} - Error",
                RequestHeader = correlationId,
                ResponseJson =
                    $"{ModuleName} failed @ {DateTime.UtcNow} - {ex.Message}, {ex.InnerException?.Message}",
                Status = "Error",
                IsError = true
            });

            return await result.SetErrorAsync(Messages.ImageEnhancement_General_Error);
        }

        return result;
    }

    /// <summary>
    /// Sends a single image enhancement request into the ImageProcessQueue
    /// </summary>
    public async Task<bool> SendImageEnhancementRequestToQueue(
        string imageLink,
        List<ImageProcessingSetting> imageProcessingSettings,
        int imageCount,
        DatabaseForm databaseForm,
        Guid createdBy,
        int priority)
    {
        try
        {
            var imageIndex = imageCount + 1;

            // Match processing settings
            var matchingSetting = imageProcessingSettings
                                      .Where(s => s.ImageNumber == imageIndex &&
                                                  s.ImageType == ImageTypeEnum.EnhanceImage)
                                      .FirstOrDefault(m => m.CategoryId == databaseForm.CategoryId)
                                  ?? imageProcessingSettings.FirstOrDefault(s =>
                                      s.ImageNumber == imageIndex &&
                                      s.ImageType == ImageTypeEnum.EnhanceImage &&
                                      s.CategoryId == null);

            var existing = _imageProcessQueueRepository.AsNoTracking()
                .Any(m => m.DatabaseFormId == databaseForm.Id &&
                          (m.TaskStatus == TaskStatus.pending.ToString() ||
                           m.TaskStatus == TaskStatus.inprogress.ToString()));

            if (matchingSetting == null || existing)
                return false;

            string sourceImageUrl = matchingSetting.SourceImageType switch
            {
                SourceImageTypeEnum.BgRemovedImage => imageLink,
                _ => imageLink
                    .Replace("EditedFiles", "files")
                    .Replace(".jpeg", ".jpg")
            };

            var enhancementData = new ImageEnhancementData
            {
                OriginalImageUrl = $"{_awsSettings.CloudfrontImageUrl}{sourceImageUrl}",
                Width = _removeBackgroundSettings.Width,
                Height = _removeBackgroundSettings.Height,
                ImageProcessConfig = Newtonsoft.Json.JsonConvert.SerializeObject(matchingSetting),
                ImageConversionApiBaseUrl =
                    $"{_removeBackgroundSettings.EnhanceImageAddress.Trim('/')}{matchingSetting.ImageProcessingModel.Path}",
                EditedImageFolderPath = imageLink.Replace(".jpeg", "_enhance.jpeg"),
                BucketName = _awsSettings.AwsBucketName
            };

            var imageProcessQueue = new ImageProcessQueue
            {
                Id = Guid.NewGuid(),
                TaskType = TaskType.imageenhancement.ToString(),
                TaskStatus = TaskStatus.pending.ToString(),
                RetryCount = 0,
                TaskData = Newtonsoft.Json.JsonConvert.SerializeObject(enhancementData),
                Priority = priority,
                CreatedById = createdBy,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DatabaseFormId = databaseForm.Id
            };

            await _imageProcessQueueRepository.AddAsync(imageProcessQueue);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{ModuleName} - Error adding image to queue: {Message}", ModuleName, ex.Message);
            return false;
        }
    }
    public async Task<double> ProgressBarByFolderNameAsync(Guid userId, Guid studioId, string date)
    {
        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var studioFromDetail = await _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.UserId == userId &&
                        w.StudioForm.StudioId == studioId &&
                        w.CreatedAt.Date == _date)
            .Select(s => new
            {
                s.StudioForm.StudioId,
                CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy")
            })
            .FirstOrDefaultAsync();

        if (studioFromDetail == null)
            return 0;

        var studioName = await _lookUpRepository.AsNoTracking()
            .Where(w => w.Id == studioFromDetail.StudioId)
            .Select(s => s.BrandName)
            .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(studioName))
            return 0;

        string folderName = $"{studioName}_{studioFromDetail.CreatedDate}";

        // ✅ Get progress percentage from repository (example logic)
        var progressBar = await _progressBarRepository.AsNoTracking()
            .FirstOrDefaultAsync(p => p.FolderName == folderName);

        if (progressBar == null)
            return 0;

        // Assume progressBar.ProgressPercentage is a numeric field (0–100)
        return progressBar.TotalCount == 0 ? 0 :
        (progressBar.CompletedCount * 100.0) / progressBar.TotalCount;
    }
}
