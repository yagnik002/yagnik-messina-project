using LinnworksAPI;

using LinnworksMacroHelpers;

using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.DatabaseForms.CacheManagers;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing import configuration.
/// </summary>
public class SyncImportConfigurationService : IImportConfigurationService
{
    private readonly IRepository<ImportConfiguration> _importConfigurationRepository;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    private readonly IRepository<LookUp> _lookUpRepository;
    public readonly ISystemLogService _systemLogService;
    private readonly IUnitOfWork _unitOfWork;

    public SyncImportConfigurationService(
        ISystemLogService systemLogService,
        IUnitOfWork unitOfWork,
        IRepository<ImportConfiguration> importConfigurationRepository,
        IRepository<LookUp> lookUpRepository,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings)
    {
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
        _lookUpRepository = lookUpRepository;
        _importConfigurationRepository = importConfigurationRepository;
        _unitOfWork = unitOfWork;
        _systemLogService = systemLogService;
    }

    /// <summary>
    /// Get import configuration
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetImportConfiguration()
    {
        try
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SyncImportConfiguration Start",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = "",
                Status = "Success",
                IsError = false
            };

            _systemLogService.Create(systemErrorLog);

            LinnworksMacroBaseStatic
                .AuthorizeByApplication(
                    Guid.Parse(_linnworkAppCredentialSettings.Token),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationId),
                    Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));

            GetImportListResponse data = LinnworksMacroBaseStatic
                .Api
                .ImportExport
                .GetImportList(new GetImportListRequest());

            if (data != null && data.register.Count != 0)
            {
                var systemErrorLog1 = new SystemLog
                {
                    ModuleName = "SyncImportConfiguration",
                    RequestHeader = "",
                    RequestJson = "",
                    ResponseJson = JsonConvert.SerializeObject(data.register),
                    Status = "Success",
                    IsError = false
                };

                _systemLogService.Create(systemErrorLog1);

                var studios = data.register.Where(x => x.FriendlyName.Contains("STUDIO")).ToList();

                var allimportConfigurations = await _importConfigurationRepository
                    .AsNoTracking()
                    .ToListAsync();

                var allStudioIds = allimportConfigurations.Select(x => x.StudioId).ToList();

                var notExistStudios = await _lookUpRepository
                    .AsNoTracking()
                    .Where(x => x.IsActive && x.LookUpMasterId == 20 && !allStudioIds.Contains(x.Id))
                    .ToListAsync();

                await AddStudiosInImportConfigurationTbl(notExistStudios);

                foreach (var studio in studios)
                {
                    if (!string.IsNullOrEmpty(studio.FriendlyName) && studio.FriendlyName.Split('-').Length > 0)
                    {
                        var sName = studio.FriendlyName.Split('-')[1].Trim();

                        var studioData = await _lookUpRepository
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.IsActive && x.LookUpMasterId == 20 && x.BrandName.ToLower() == sName.ToLower());

                        if (studioData != null)
                        {
                            var isExist = await _importConfigurationRepository
                                .AsNoTracking()
                                .FirstOrDefaultAsync(x => x.StudioId == studioData.Id);

                            if (isExist != null)
                            {
                                isExist.ImportId = studio.Id;
                                isExist.FriendlyName = studio.FriendlyName;
                                isExist.ImportStatus = studio.ImportStatus;
                                isExist.IsQueued = studio.IsQueued;
                                isExist.Enabled = studio.Enabled;
                                isExist.IsNew = studio.IsNew;
                                await _importConfigurationRepository.UpdateAsync(isExist);
                            }
                            else
                            {
                                await _importConfigurationRepository.AddAsync(new ImportConfiguration()
                                {
                                    StudioId = studioData.Id,
                                    ImportId = studio.Id,
                                    FriendlyName = studio.FriendlyName,
                                    ImportStatus = studio.ImportStatus,
                                    IsQueued = studio.IsQueued,
                                    Enabled = studio.Enabled,
                                    IsNew = studio.IsNew

                                });
                            }
                        }
                    }
                    else
                    {
                        var systemErrorLog2 = new SystemLog()
                        {
                            ModuleName = "SyncImportConfiguration",
                            RequestHeader = "",
                            RequestJson = "",
                            ResponseJson = "Studio name is not found",
                            Status = "Error",
                            IsError = false
                        };

                        _systemLogService.Create(systemErrorLog2);
                    }
                }
                await _unitOfWork.CommitAsync();

                ClearCache();
            }
            else
            {
                var systemErrorLog2 = new SystemLog()
                {
                    ModuleName = "SyncImportConfiguration",
                    RequestHeader = "",
                    RequestJson = "",
                    ResponseJson = "Data not found",
                    Status = "Error",
                    IsError = false
                };

                _systemLogService.Create(systemErrorLog2);
            }
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "SyncImportConfiguration",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Import Configuratio Failed Catch Exception",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
        }
        return await new Result()
            .SetSuccessAsync("success");
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        DatabaseFormCacheManager.ClearCache();
    }

    /// <summary>
    /// Add studios in import configuration table
    /// </summary>
    /// <param name="lookUps"></param>
    /// <returns></returns>
    private async Task AddStudiosInImportConfigurationTbl(List<LookUp> lookUps)
    {
        foreach (var lookup in lookUps)
        {
            await _importConfigurationRepository.AddAsyncDettech(new ImportConfiguration()
            {
                StudioId = lookup.Id
            });

            ClearCache();
        }
    }
}
