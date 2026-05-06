using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync archived studio form.
/// </summary>
public class SyncArchivedStudioFormService : ISyncArchivedStudioFormService
{
    private readonly IRepository<StudioForm> _studioFormRepository;
    private readonly IRepository<StudioFormCategoryOptionDetail> _studioFormCategoryOptionDetailRepository;
    private readonly IRepository<StudioManagementTime> _studioManagementTimeRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IRepository<DatabaseFormCategoryOptionDetail> _databaseFormCategoryOptionDetailRepository;
    private readonly IRepository<DatabaseFormDoNotUseImages> _databaseFormDoNotUseImagesRepository;
    private readonly IRepository<DatabaseFormImages> _databaseFormImagesRepository;
    private readonly IRepository<DatabaseFormReviewTimeManagement> _databaseFormReviewTimeManagementRepository;
    private readonly IRepository<DatabaseFormTimeManagement> _databaseFormTimeManagementRepository;
    private readonly ISystemLogService _systemLogService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<GeneralSettings> _generalSettingsRepository;


    public SyncArchivedStudioFormService(
        IRepository<StudioForm> studioFormRepository,
        IRepository<StudioFormCategoryOptionDetail> studioFormCategoryOptionDetailRepository,
        IRepository<StudioManagementTime> studioManagementTimeRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IRepository<DatabaseFormCategoryOptionDetail> databaseFormCategoryOptionDetailRepository,
        IRepository<DatabaseFormDoNotUseImages> databaseFormDoNotUseImagesRepository,
        IRepository<DatabaseFormImages> databaseFormImagesRepository,
        IRepository<DatabaseFormReviewTimeManagement> databaseFormReviewTimeManagementRepository,
        IRepository<DatabaseFormTimeManagement> databaseFormTimeManagementRepository,
        ISystemLogService systemLogService,
        IUnitOfWork unitOfWork,
        IRepository<GeneralSettings> generalSettingsRepository)
    {
        _studioFormRepository = studioFormRepository;
        _studioFormCategoryOptionDetailRepository = studioFormCategoryOptionDetailRepository;
        _studioManagementTimeRepository = studioManagementTimeRepository;
        _databaseFormRepository = databaseFormRepository;
        _databaseFormCategoryOptionDetailRepository = databaseFormCategoryOptionDetailRepository;
        _databaseFormDoNotUseImagesRepository = databaseFormDoNotUseImagesRepository;
        _databaseFormImagesRepository = databaseFormImagesRepository;
        _databaseFormReviewTimeManagementRepository = databaseFormReviewTimeManagementRepository;
        _databaseFormTimeManagementRepository = databaseFormTimeManagementRepository;
        _systemLogService = systemLogService;
        _unitOfWork = unitOfWork;
        _generalSettingsRepository = generalSettingsRepository;
    }

    /// <summary>
    /// Delete all studio related data after archive date is more than 30 days.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> ArchivedStudioFormPermanentDelete()
    {
        try
        {
            var deleteArchiveDaysSettings = _generalSettingsRepository
                .Get(m => m.Key == "DELETE_ARCHIVE_DAYS")
                .ToList();

            int deleteArchiveDays = (deleteArchiveDaysSettings?.Count > 0
                ? Convert.ToInt32(deleteArchiveDaysSettings.FirstOrDefault()?.Value)
                : 30) * -1;

            var studioForms = _studioFormRepository
                .AsNoTracking()
                .Where(w => w.IsArchive && w.ArchiveDate != null && w.ArchiveDate < DateTime.UtcNow.AddDays(deleteArchiveDays))
                .ToList();

            foreach (var item in studioForms)
            {
                // check if database is exist and also archived then only do delete process otherwise skip
                var isDbForms = _databaseFormRepository
                    .AsNoTracking()
                    .Any(a => a.StudioFormId == item.Id && !a.IsArchive);

                if (isDbForms)
                {
                    // do not delete anything
                }
                else
                {
                    // delete process

                    // delete StudioFormCategoryOptionDetail if found
                    var categoryOptions = _studioFormCategoryOptionDetailRepository
                        .AsNoTracking()
                        .Where(w => w.StudioFormId == item.Id)
                        .ToList();

                    foreach (var categoryOption in categoryOptions)
                    {
                        _studioFormCategoryOptionDetailRepository.Delete(categoryOption.Id);
                    }

                    // delete StudioManagementTime if found
                    var managementTimes = _studioManagementTimeRepository
                        .AsNoTracking()
                        .Where(w => w.StudioFormId == item.Id)
                        .ToList();

                    foreach (var managementTime in managementTimes)
                    {
                        _studioManagementTimeRepository.Delete(managementTime.Id);
                    }

                    // delete database form if found
                    var databaseForms = _databaseFormRepository
                        .AsNoTracking()
                        .Where(w => w.StudioFormId == item.Id)
                        .ToList();

                    foreach (var databaseForm in databaseForms)
                    {
                        // delete database form releated other table records

                        //DatabaseFormCategoryOptionDetail
                        var dbCategoryOptions = _databaseFormCategoryOptionDetailRepository
                            .AsNoTracking()
                            .Where(w => w.DatabaseFormId == databaseForm.Id)
                            .ToList();

                        foreach (var dbCategoryOption in dbCategoryOptions)
                        {
                            _databaseFormCategoryOptionDetailRepository.Delete(dbCategoryOption.Id);
                        }

                        //DatabaseFormDoNotUseImages
                        var dbDoNotUseImages = _databaseFormDoNotUseImagesRepository
                            .AsNoTracking()
                            .Where(w => w.DatabaseFormId == databaseForm.Id)
                            .ToList();

                        foreach (var dbDoNotUseImage in dbDoNotUseImages)
                        {
                            _databaseFormDoNotUseImagesRepository.Delete(dbDoNotUseImage.Id);
                        }

                        //DatabaseFormImages
                        var dbImages = _databaseFormImagesRepository
                            .AsNoTracking()
                            .Where(w => w.DatabaseFormId == databaseForm.Id)
                            .ToList();

                        foreach (var dbImage in dbImages)
                        {
                            _databaseFormImagesRepository.Delete(dbImage.Id);
                        }

                        //DatabaseFormReviewTimeManagement
                        var dbReviewTimeManagements = _databaseFormReviewTimeManagementRepository
                            .AsNoTracking()
                            .Where(w => w.DatabaseFormId == databaseForm.Id)
                            .ToList();

                        foreach (var dbReviewTimeManagement in dbReviewTimeManagements)
                        {
                            _databaseFormReviewTimeManagementRepository.Delete(dbReviewTimeManagement.Id);
                        }

                        //DatabaseFormTimeManagement
                        var dbTimeManagements = _databaseFormTimeManagementRepository
                            .AsNoTracking()
                            .Where(w => w.DatabaseFormId == databaseForm.Id)
                            .ToList();

                        foreach (var dbTimeManagement in dbTimeManagements)
                        {
                            _databaseFormTimeManagementRepository.Delete(dbTimeManagement.Id);
                        }

                        _databaseFormRepository.Delete(databaseForm.Id);
                    }

                    _studioFormRepository.Delete(item.Id);
                    _unitOfWork.Commit();
                }
            }
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "Sync Archived Studio Form Catch Exception Error",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Sync Archived Studio Form Catch Exception Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }

        return await new Result().SetSuccessAsync("success");
    }

}
