using Rishvi.Modules.Core.Aws;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync archived database form.
/// </summary>
public class SyncArchivedDatabaseFormService : ISyncArchivedDatabaseFormService
{
    private readonly IRepository<StudioForm> _studioFormRepository;
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IRepository<DatabaseFormCategoryOptionDetail> _databaseFormCategoryOptionDetailRepository;
    private readonly IRepository<DatabaseFormDoNotUseImages> _databaseFormDoNotUseImagesRepository;
    private readonly IRepository<DatabaseFormImages> _databaseFormImagesRepository;
    private readonly IRepository<DatabaseFormReviewTimeManagement> _databaseFormReviewTimeManagementRepository;
    private readonly IRepository<DatabaseFormTimeManagement> _databaseFormTimeManagementRepository;
    private readonly ISystemLogService _systemLogService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AwsS3 _awsStore;
    private readonly AwsSettings _awsSettings;
    private readonly IRepository<GeneralSettings> _generalSettingsRepository;


    public SyncArchivedDatabaseFormService(
        IRepository<StudioForm> studioFormRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IRepository<DatabaseFormCategoryOptionDetail> databaseFormCategoryOptionDetailRepository,
        IRepository<DatabaseFormDoNotUseImages> databaseFormDoNotUseImagesRepository,
        IRepository<DatabaseFormImages> databaseFormImagesRepository,
        IRepository<DatabaseFormReviewTimeManagement> databaseFormReviewTimeManagementRepository,
        IRepository<DatabaseFormTimeManagement> databaseFormTimeManagementRepository,
        ISystemLogService systemLogService,
        IUnitOfWork unitOfWork,
        AwsS3 awsStore,
        IOptions<AwsSettings> awsSettings,
        IRepository<GeneralSettings> generalSettingsRepository)
    {
        _studioFormRepository = studioFormRepository;
        _databaseFormRepository = databaseFormRepository;
        _databaseFormCategoryOptionDetailRepository = databaseFormCategoryOptionDetailRepository;
        _databaseFormDoNotUseImagesRepository = databaseFormDoNotUseImagesRepository;
        _databaseFormImagesRepository = databaseFormImagesRepository;
        _databaseFormReviewTimeManagementRepository = databaseFormReviewTimeManagementRepository;
        _databaseFormTimeManagementRepository = databaseFormTimeManagementRepository;
        _systemLogService = systemLogService;
        _unitOfWork = unitOfWork;
        _awsStore = awsStore;
        _awsSettings = awsSettings.Value;
        _generalSettingsRepository = generalSettingsRepository;
    }

    /// <summary>
    /// Permanent delete all archived database form data.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> ArchivedDatabaseFormPermanentDelete()
    {
        try
        {
            var deleteArchiveDaysSettings = _generalSettingsRepository
                .Get(m => m.Key == "DELETE_ARCHIVE_DAYS")
                .ToList();

            int deleteArchiveDays = (deleteArchiveDaysSettings?.Count > 0 ? Convert.ToInt32(deleteArchiveDaysSettings.FirstOrDefault()?.Value) : 30) * -1;

            var databaseForms = _databaseFormRepository.AsNoTracking().Where(w => w.IsArchive && w.ArchiveDate != null && w.ArchiveDate < DateTime.UtcNow.AddDays(deleteArchiveDays)).ToList();

            //group by all database forms by user, studio, date, export time
            var databaseFormGroups = _databaseFormRepository
                .AsNoTracking()
                .Include(i => i.StudioForm)
                .Include(i => i.User)
                .Where(w => !w.IsDelete && w.CreatedAt < DateTime.UtcNow.AddDays(deleteArchiveDays))
                .GroupBy(g => new
                {
                    g.StudioForm.Studio.Id,
                    g.StudioForm.Studio.BrandName,
                    g.UserId,
                    g.User.Name,
                    g.CreatedAt.Date
                })
                .Select(s => new DatabaseFormGroupByListDto()
                {
                    StudioId = s.Key.Id,
                    StudioName = s.Key.BrandName,
                    UserId = s.Key.UserId,
                    UserName = s.Key.Name,
                    CreatedAt = s.Key.Date,
                    NoOfItems = s.Count()
                })
                .ToList();

            foreach (var item in databaseFormGroups)
            {
                var allDatabaseForms = _databaseFormRepository
                    .AsNoTracking()
                    .Include(i => i.StudioForm)
                    .Where(w => w.UserId == item.UserId && w.StudioForm.Studio.Id == item.StudioId
                        && w.CreatedAt.Date == item.CreatedAt).ToList();

                var existAllDbFormInArchived = allDatabaseForms.Count(w => databaseForms.Contains(w));

                if (allDatabaseForms.Count == existAllDbFormInArchived)
                {
                    var studio = _studioFormRepository.AsNoTracking()
                        .FirstOrDefault(f => f.Id == allDatabaseForms[0].StudioForm.Id);

                    if (studio != null)
                    {
                        var folderDirectory = item.StudioName + "_" + studio.CreatedAt.ToString("dd-MM-yyyy");

                        // delete this folderDirectory from s3
                        await _awsStore.DeleteFolder(folderDirectory, _awsSettings);
                    }
                }
            }

            foreach (var databaseForm in databaseForms)
            {
                // delete process
                // delete database form releated other table records

                //DatabaseFormCategoryOptionDetail
                var dbCategoryOptions = _databaseFormCategoryOptionDetailRepository
                    .AsNoTracking()
                    .Where(w => w.DatabaseFormId == databaseForm.Id).ToList();

                foreach (var dbCategoryOption in dbCategoryOptions)
                {
                    _databaseFormCategoryOptionDetailRepository.Delete(dbCategoryOption.Id);
                }

                //DatabaseFormDoNotUseImages
                var dbDoNotUseImages = _databaseFormDoNotUseImagesRepository
                    .AsNoTracking()
                    .Where(w => w.DatabaseFormId == databaseForm.Id).ToList();

                foreach (var dbDoNotUseImage in dbDoNotUseImages)
                {
                    _databaseFormDoNotUseImagesRepository.Delete(dbDoNotUseImage.Id);
                }

                //DatabaseFormImages
                var dbImages = _databaseFormImagesRepository
                    .AsNoTracking()
                    .Where(w => w.DatabaseFormId == databaseForm.Id).ToList();

                foreach (var dbImage in dbImages)
                {
                    _databaseFormImagesRepository.Delete(dbImage.Id);
                }

                //DatabaseFormReviewTimeManagement
                var dbReviewTimeManagements = _databaseFormReviewTimeManagementRepository
                    .AsNoTracking()
                    .Where(w => w.DatabaseFormId == databaseForm.Id).ToList();

                foreach (var dbReviewTimeManagement in dbReviewTimeManagements)
                {
                    _databaseFormReviewTimeManagementRepository.Delete(dbReviewTimeManagement.Id);
                }

                //DatabaseFormTimeManagement
                var dbTimeManagements = _databaseFormTimeManagementRepository
                    .AsNoTracking()
                    .Where(w => w.DatabaseFormId == databaseForm.Id).ToList();

                foreach (var dbTimeManagement in dbTimeManagements)
                {
                    _databaseFormTimeManagementRepository.Delete(dbTimeManagement.Id);
                }

                _databaseFormRepository.Delete(databaseForm.Id);
                _unitOfWork.Commit();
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
