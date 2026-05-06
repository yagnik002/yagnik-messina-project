using System.Data.SqlClient;
using System.Globalization;

using Amazon.S3;

using Hangfire.Server;

using Humanizer;

using LinnworksMacroHelpers;

using Microsoft.Extensions.Caching.Memory;

using Newtonsoft.Json.Serialization;

using Rishvi.Helpers;
using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.BrandTagsManagement.Services;
using Rishvi.Modules.CategoryOptions.Models;
using Rishvi.Modules.ConditionComments.Models;
using Rishvi.Modules.Core.Authorization;
using Rishvi.Modules.Core.Aws;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Dashboard.Models.DTOs;
using Rishvi.Modules.DatabaseForms.CacheManagers;
using Rishvi.Modules.DatabaseForms.Filters;
using Rishvi.Modules.DatabaseForms.ListOrders;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;
using Rishvi.Modules.DatabaseForms.Validators;
using Rishvi.Modules.ImageProcessingSettings.Models;
using Rishvi.Modules.DescriptionLabels.Models;
using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.Types.Models;

using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace Rishvi.Modules.DatabaseForms.Services;

/// <summary>
/// Service for managing database forms.
/// </summary>
public partial class DatabaseFormService : IDatabaseFormService
{
    private readonly IRepository<DatabaseForm> _databaseFormRepository;
    private readonly IRepository<LookUp> _lookUpRepository;
    private readonly IRepository<DatabaseFormCategoryOptionDetail> _databaseFormCategoryOptionDetailRepository;
    private readonly IRepository<DatabaseFormImages> _databaseFormImagesRepository;
    private readonly IRepository<DatabaseFormDoNotUseImages> _databaseFormDoNotUseImagesRepository;
    private readonly IRepository<StudioManagementTime> _studioManagementTimeRepository;
    private readonly IRepository<ErrorLog> _errorLogRepository;
    private readonly IRepository<StudioForm> _studioFormRepository;
    private readonly IRepository<DatabaseFormTimeManagement> _databaseFormTimeManagementRepository;
    private readonly IRepository<DatabaseFormReviewTimeManagement> _reviewTimeManagementRepository;
    private readonly IRepository<ProgressBarDetail> _progressBarRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly DatabaseFormEditValidator _databaseFormEditValidator;
    private readonly DatabaseFormImageValidator _databaseFormImageValidator;
    private readonly DatabaseFormDoNotUseImageValidator _databaseFormDoNotUseImageValidator;
    private readonly DatabaseFormDeleteValidator _databaseFormDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly FtpSettings _ftpSettings;
    private readonly ConnectionStringSettings _connectionStringSettings;
    private readonly IErrorLogService _errorLogService;
    private readonly IRepository<ImportConfiguration> _importConfigurationRepository;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;
    private readonly IRepository<DatabaseFormNotWorkingImages> _databaseFormNotWorkingImagesRepository;
    private readonly IRepository<LookUp> _lookupRepository;
    private readonly AwsS3 _awsStore;
    private readonly AwsSettings _awsSettings;
    private readonly RemoveBackgroundSettings _removeBackgroundSettings;
    private readonly ISystemLogService _systemLogService;
    private readonly AwsSqsHelper _awsSqsHelper;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly DatabaseFormReviewValidator _databaseFormReviewValidator;
    private readonly IRepository<DescriptionLabel> _descriptionLabelRepository;
    private readonly IRepository<ConditionComment> _conditionCommentRepository;
    private readonly IRepository<Notes.Models.Notes> _notesRepository;
    private readonly IRepository<Tags.Models.Tags> _tagsRepository;
    private readonly IRepository<GeneralSettings> _generalSettingsRepository;
    private readonly IRepository<EbayCategory> _ebayCategoryRepository;
    private readonly IRepository<CategoryOption> _categoryOptionRepository;
    private readonly IRepository<Size> _sizeRepository;
    private readonly IRepository<AisteticData> _aisteticDataRepository;
    private readonly IRepository<ItemType> _itemTypeRepository;
    private readonly IRepository<ImageProcessingSetting> _imageProcessingSettingRepository;
    private readonly IRepository<ImageProcessQueue> _imageProcessQueueRepository;
    private readonly ILogger<DatabaseFormService> _logger;
    private readonly IAmazonS3 _s3Client;
    private readonly IRepository<FabricsFitsType> _fabricsFitTypeRepository;
    private readonly IRepository<FeaturesType> _featuresTypeRepository;
    private readonly IBrandTagsAdminService _brandTagsAdminService;
    private readonly AIsteticService _aisteticService;
    private readonly IMemoryCache _memoryCache;
    private readonly RemoveS3EditedImagesRequestValidator _removeS3EditedImagesRequestValidator;

    public DatabaseFormService(
        IRepository<Notes.Models.Notes> notesRepository,
        IRepository<ConditionComment> conditionCommentRepository,
        IRepository<DescriptionLabel> descriptionLabelRepository,
        IRepository<ProgressBarDetail> progressBarRepository,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings,
        IRepository<ImportConfiguration> importConfigurationRepository,
        IRepository<DatabaseForm> databaseFormRepository,
        IRepository<LookUp> lookUpRepository,
        IRepository<DatabaseFormCategoryOptionDetail> databaseFormCategoryOptionDetailRepository,
        IRepository<DatabaseFormImages> databaseFormImagesRepository,
        IRepository<DatabaseFormDoNotUseImages> databaseFormDoNotUseImagesRepository,
        IRepository<StudioForm> studioFormRepository,
        IRepository<StudioFormCategoryOptionDetail> studioFormCategoryOptionDetailRepository,
        IRepository<StudioManagementTime> studioManagementTimeRepository,
        IRepository<ErrorLog> errorLogRepository,
        IRepository<DatabaseFormTimeManagement> databaseFormTimeManagementRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IOptions<FtpSettings> ftpSettings,
        DatabaseFormEditValidator databaseFormEditValidator,
        DatabaseFormImageValidator databaseFormImageValidator,
        DatabaseFormDeleteValidator databaseFormDeleteValidator,
        DatabaseFormDoNotUseImageValidator databaseFormDoNotUseImageValidator,
        IAdminUserService adminUserService,
        IOptions<ConnectionStringSettings> connectionStrings,
        IErrorLogService errorLogService,
        ISystemLogService systemLogService,
        IRepository<DatabaseFormReviewTimeManagement> reviewTimeManagementRepository,
        IRepository<DatabaseFormNotWorkingImages> databaseFormNotWorkingImagesRepository,
        IRepository<LookUp> lookupRository,
        DatabaseFormNotWorkingImageValidator databaseFormNotWorkingImageValidator,
        AwsS3 awsStore,
        IOptions<AwsSettings> awsSettings,
        IOptions<RemoveBackgroundSettings> removeBackgroundSettings,
        AwsSqsHelper awsSqsHelper,
        IHttpClientFactory httpClientFactory,
        IRepository<Tags.Models.Tags> tagsRepository,
        DatabaseFormReviewValidator databaseFormReviewValidator,
        IRepository<GeneralSettings> generalSettingsRepository,
        IRepository<EbayCategory> ebayCategoryRepository,
        IRepository<CategoryOption> categoryOptionRepository,
        IRepository<Size> sizeRepository,
        IRepository<FabricsFitsType> fabricsFitTypeRepository,
        IRepository<FeaturesType> featuresTypeRepository,
        IBrandTagsAdminService brandTagsAdminService,
        IRepository<ExportedbyUsers> exportedbyUsersRepository,
        IRepository<AisteticData> aisteticDataRepository,
        AIsteticService aIsteticService,
        IMemoryCache memoryCache,
        IRepository<ItemType> itemTypeRepository,
        IRepository<ImageProcessingSetting> imageProcessingSettingRepository,
        IRepository<ImageProcessQueue> imageProcessQueueRepository,
        ILogger<DatabaseFormService> logger,
        IAmazonS3 s3Client,
        RemoveS3EditedImagesRequestValidator removeS3EditedImagesRequestValidator
    )
    {
        _tagsRepository = tagsRepository;
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
        _databaseFormRepository = databaseFormRepository;
        _lookUpRepository = lookUpRepository;
        _databaseFormCategoryOptionDetailRepository = databaseFormCategoryOptionDetailRepository;
        _databaseFormImagesRepository = databaseFormImagesRepository;
        _databaseFormDoNotUseImagesRepository = databaseFormDoNotUseImagesRepository;
        _studioFormRepository = studioFormRepository;
        _databaseFormTimeManagementRepository = databaseFormTimeManagementRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _databaseFormEditValidator = databaseFormEditValidator;
        _databaseFormImageValidator = databaseFormImageValidator;
        _databaseFormDoNotUseImageValidator = databaseFormDoNotUseImageValidator;
        _databaseFormDeleteValidator = databaseFormDeleteValidator;
        _adminUserService = adminUserService;
        _ftpSettings = ftpSettings.Value;
        _connectionStringSettings = connectionStrings.Value;
        _studioManagementTimeRepository = studioManagementTimeRepository;
        _errorLogService = errorLogService;
        _errorLogRepository = errorLogRepository;
        _importConfigurationRepository = importConfigurationRepository;
        _progressBarRepository = progressBarRepository;
        _databaseFormNotWorkingImagesRepository = databaseFormNotWorkingImagesRepository;
        _reviewTimeManagementRepository = reviewTimeManagementRepository;
        _awsStore = awsStore;
        _awsSettings = awsSettings.Value;
        _lookupRepository = lookUpRepository;
        _removeBackgroundSettings = removeBackgroundSettings.Value;
        _systemLogService = systemLogService;
        _awsSqsHelper = awsSqsHelper;
        _httpClientFactory = httpClientFactory;
        _databaseFormReviewValidator = databaseFormReviewValidator;
        _notesRepository = notesRepository;
        _conditionCommentRepository = conditionCommentRepository;
        _descriptionLabelRepository = descriptionLabelRepository;
        _generalSettingsRepository = generalSettingsRepository;
        _ebayCategoryRepository = ebayCategoryRepository;
        _categoryOptionRepository = categoryOptionRepository;
        _sizeRepository = sizeRepository;
        _brandTagsAdminService = brandTagsAdminService;
        _aisteticService = aIsteticService;
        _aisteticDataRepository = aisteticDataRepository;
        _memoryCache = memoryCache;
        _itemTypeRepository = itemTypeRepository;
        _imageProcessingSettingRepository = imageProcessingSettingRepository;
        _imageProcessQueueRepository = imageProcessQueueRepository;
        _logger = logger;
        _s3Client = s3Client;
        _removeS3EditedImagesRequestValidator = removeS3EditedImagesRequestValidator;
        _fabricsFitTypeRepository = fabricsFitTypeRepository;
        _featuresTypeRepository = featuresTypeRepository;
    }

    /// <summary>
    /// Update the price of a database form.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="price"></param>
    /// <returns></returns>
    public async Task<Result> UpdatePriceAsync(
        Guid id,
        decimal price)
    {
        var dbform = await _databaseFormRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id);

        if (dbform != null)
        {
            dbform.Price = price;

            await _databaseFormRepository
                .UpdateAsync(dbform);
        }

        await _unitOfWork
            .CommitAsync();

        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordSaved);
    }

    public async Task<Result> GetDatabaseFormGroupByAsync(
        DatabaseFormGroupByFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new DatabaseFormGroupByFilterDto();
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);

        var result = new Result();

        try
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                SqlCommand cmd = new SqlCommand("GetDatabaseFormSet", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudioId", filter.StudioId.HasValue ? filter.StudioId : DBNull.Value);
                cmd.Parameters.AddWithValue("@loggedin_user_ID", loggedInUserId.ToString());
                cmd.Parameters.AddWithValue("@user_ID", filter.UserId.HasValue ? filter.UserId : DBNull.Value);
                cmd.Parameters.AddWithValue("@IsArchive", filter.IsArchive);
                cmd.Parameters.AddWithValue("@Page", filter.Page);
                cmd.Parameters.AddWithValue("@Size", filter.Size);
                cmd.Parameters.AddWithValue("@SortColumn", filter.SortColumn);
                cmd.Parameters.AddWithValue("@SortType", filter.SortType);
                cmd.Parameters.AddWithValue("@FromCreatedAt", filter.FromCreatedAt != null ? filter.FromCreatedAt.Value.ToString("dd/MMM/yyyy") : DBNull.Value);
                cmd.Parameters.AddWithValue("@ToCreatedAt", filter.ToCreatedAt != null ? filter.ToCreatedAt.Value.ToString("dd/MMM/yyyy") : DBNull.Value);
                cmd.Parameters.AddWithValue("@AssignedUserId", !string.IsNullOrEmpty(filter.AssignedUserId) ? filter.AssignedUserId : DBNull.Value);
                cmd.Parameters.AddWithValue("@TagsIds", filter.TagsId.HasValue ? filter.TagsId : DBNull.Value);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                conn.Close();
            }

            List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();
            result = await new Result().SetDataAsync(dynamicDt);
            result.Paging = new Paging()
            {
                Page = filter.Page,
                Size = filter.Size,
                SortType = filter.SortType,
                SortColumn = filter.SortColumn,
                Total = ds.Tables[0].Rows.Count > 0 ? Convert.ToInt16(ds.Tables[0].Rows[0]["TotalRecord"]) : 0
            };


            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            return await Task.FromResult(await result.SetErrorAsync(ex.Message));
        }
    }

    /// <summary>
    /// Fill the AI progress bar for each row in the dataset.
    /// </summary>
    /// <param name="ds"></param>
    /// <returns></returns>
    public async Task FillAIProgressBar(DataSet ds)
    {
        if (ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
        {
            ds.Tables[0].Columns.Add("AiImageProgressBar", typeof(string));
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                string studioId = row["StudioId"].ToString();
                string userId = row["UserId"].ToString();
                string createdAt = row["CreatedAt"].ToString();
                DateTime createdDate = DateTime.ParseExact(createdAt, "dd/MM/yyyy", null);
                var result = await ProgressBarForAIImages(new DatabaseFormFilterDto()
                {
                    StudioId = Guid.Parse(studioId),
                    Date = createdDate,
                    UserId = Guid.Parse(userId)
                });

                row["AiImageProgressBar"] = result.Data;
            }
        }
    }

    /// <summary>
    /// Get size suggestions based on the provided criteria.
    /// </summary>
    /// <param name="sizeSuggestionDto"></param>
    /// <returns></returns>
    public async Task<Result> GetSizeSuggestions(SizeSuggestionDto sizeSuggestionDto)
    {
        var result = new Result();
        try
        {
            var aisteticData = await _aisteticDataRepository.Get().FirstOrDefaultAsync(m => m.DatabaseFormId == sizeSuggestionDto.DatabaseformId);
            string gender = string.Empty;
            if (string.IsNullOrEmpty(sizeSuggestionDto.Gender))
            {
                gender = aisteticData?.Gender;
            }
            else
            {
                gender = (await _lookupRepository.AsNoTracking().FirstAsync(s => s.Id == Guid.Parse(sizeSuggestionDto.Gender)))?.BrandName;
            }

            string ebayCategory = string.Empty;
            if (string.IsNullOrEmpty(sizeSuggestionDto.EbayCategoryId) && aisteticData != null)
            {
                ebayCategory = (await _ebayCategoryRepository.AsNoTracking().FirstAsync(s => s.EbayCategoryName == aisteticData.EbayCategory))?.EbayCategoryCode;
            }
            else
            {
                ebayCategory = (await _ebayCategoryRepository.AsNoTracking().FirstAsync(s => s.Id == Guid.Parse(sizeSuggestionDto.EbayCategoryId)))?.EbayCategoryCode;
            }

            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                SqlCommand cmd = new SqlCommand("GetSizeSuggestions", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@EbayCategoryId", ebayCategory);
                cmd.Parameters.AddWithValue("@ArmpitToArmpit", string.Empty);
                cmd.Parameters.AddWithValue("@Length", string.Empty);
                cmd.Parameters.AddWithValue("@CollarToHem", string.Empty);
                cmd.Parameters.AddWithValue("@UKShoeSize", string.Empty);
                cmd.Parameters.AddWithValue("@Rise", string.Empty);
                cmd.Parameters.AddWithValue("@UsShoeSize", string.Empty);
                cmd.Parameters.AddWithValue("@SoleLength", string.Empty);
                cmd.Parameters.AddWithValue("@Height", string.Empty);
                cmd.Parameters.AddWithValue("@Width", string.Empty);
                cmd.Parameters.AddWithValue("@ChestSize", string.Empty);
                cmd.Parameters.AddWithValue("@Waist", string.Empty);
                cmd.Parameters.AddWithValue("@ArmpitToCuff", string.Empty);
                cmd.Parameters.AddWithValue("@EUShoeSize", string.Empty);
                cmd.Parameters.AddWithValue("@Circumference", string.Empty);
                cmd.Parameters.AddWithValue("@HeelHight", string.Empty);

                if (sizeSuggestionDto.CategoryOptions?.Count > 0)
                {
                    foreach (var item in sizeSuggestionDto.CategoryOptions)
                    {
                        if (Convert.ToString(item["categoryOptionName"]) == "Armpit to armpit (inches)")
                        {
                            cmd.Parameters["@ArmpitToArmpit"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Length (inches)")
                        {
                            cmd.Parameters["@Length"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Collar to hem (inches)")
                        {
                            cmd.Parameters["@CollarToHem"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "UK Shoe Size")
                        {
                            cmd.Parameters["@UKShoeSize"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Rise (inches)")
                        {
                            cmd.Parameters["@Rise"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "US Shoe Size")
                        {
                            cmd.Parameters["@UsShoeSize"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Sole Length")
                        {
                            cmd.Parameters["@SoleLength"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Height (inches)")
                        {
                            cmd.Parameters["@Height"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Width (inches)")
                        {
                            cmd.Parameters["@Width"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Chest Size")
                        {
                            cmd.Parameters["@ChestSize"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Waist (inches)")
                        {
                            cmd.Parameters["@Waist"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Armpit to cuff (inches)")
                        {
                            cmd.Parameters["@ArmpitToCuff"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "EU Shoe Size")
                        {
                            cmd.Parameters["@EUShoeSize"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Circumference (inches)")
                        {
                            cmd.Parameters["@Circumference"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                        else if (Convert.ToString(item["categoryOptionName"]) == "Heel Height (inches)")
                        {
                            cmd.Parameters["@HeelHight"].Value = Convert.ToString(item["categoryOptionValue"]);
                        }
                    }
                }

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                conn.Close();
            }


            List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();
            result = await new Result().SetDataAsync(dynamicDt);
            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            return await Task.FromResult(await result.SetErrorAsync(ex.Message));
        }
    }

    /// <summary>
    /// Get sure sizing
    /// </summary>
    /// <param name="genderId"></param>
    /// <param name="ebayCategory"></param>
    /// <param name="sizeId"></param>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public async Task<Result> GetSureSizing(string genderId, string ebayCategory, string sizeId, string databaseFormId)
    {
        var result = new Result();
        try
        {
            if (string.IsNullOrEmpty(genderId) || sizeId == "null" || genderId == "null" || ebayCategory == "null" || string.IsNullOrEmpty(ebayCategory) || string.IsNullOrEmpty(sizeId))
            {
                return result;

            }
            result = _memoryCache.Get<Result>($"SURESIZING_{genderId}_{ebayCategory}_{sizeId}");
            if (result == null)
            {
                string gender = string.Empty;
                string ebayCategoryId = string.Empty;
                if (genderId == "-1" || ebayCategory == "-1")
                {
                    var aisteticData = await _aisteticDataRepository.Get().FirstOrDefaultAsync(m => m.DatabaseFormId == Guid.Parse(databaseFormId));
                    if (aisteticData != null)
                    {
                        if (genderId == "-1")
                        {
                            gender = aisteticData.Gender;
                        }

                        if (ebayCategory == "-1")
                        {
                            var ebay = await _ebayCategoryRepository.Get().FirstOrDefaultAsync(m => m.EbayCategoryName == aisteticData.EbayCategory);
                            ebayCategory = ebay.EbayCategoryCode;
                        }
                    }
                }
                else
                {
                    gender = (await _lookupRepository.AsNoTracking().FirstAsync(s => s.Id == Guid.Parse(genderId)))?.BrandName;
                    ebayCategoryId = (await _ebayCategoryRepository.AsNoTracking().FirstAsync(s => s.Id == Guid.Parse(ebayCategory)))?.EbayCategoryCode;
                }
                string size = (await _sizeRepository.AsNoTracking().FirstAsync(s => s.Id == Guid.Parse(sizeId)))?.SizeName;

                DataSet ds = new DataSet();
                using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
                {
                    SqlCommand cmd = new SqlCommand("GetSureSizing", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Size", size);
                    cmd.Parameters.AddWithValue("@EbayCategoryId", ebayCategoryId);
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    da.Fill(ds);
                    conn.Close();
                }


                List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();
                result = await new Result().SetDataAsync(dynamicDt);
                _memoryCache.Set($"SURESIZING_{genderId}_{ebayCategory}_{sizeId}", result, TimeSpan.FromMinutes(5));
            }

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            return await Task.FromResult(await result.SetErrorAsync(ex.Message));
        }
    }

    /// <summary>
    /// Method is used to get the tags for database forms.
    /// </summary>
    /// <param name="studioid"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public async Task<Result> GetTagsByStudio(Guid studioid, DateTime date)
    {
        List<KeyValueDto> tags = new List<KeyValueDto>();
        var dbforms = _databaseFormRepository.AsNoTracking().Where(w => w.StudioForm.StudioId == studioid && w.CreatedAt.Date == date).ToList();

        if (dbforms != null && dbforms.Count > 0)
        {

            foreach (var stu in dbforms)
            {
                if (!string.IsNullOrEmpty(stu.TagsIds))
                {
                    var data = stu.TagsIds.Split(',');

                    foreach (var d in data)
                    {
                        var tage = _tagsRepository.GetById(new Guid(d));
                        if (tage != null)
                        {
                            tags.Add(new KeyValueDto
                            {
                                Key = Convert.ToString(tage.Id),
                                Value = Convert.ToString(tage.TagsName)

                            });
                        }
                    }
                }
            }
        }
        return await new Result().SetDataAsync(tags.Distinct());
    }

    /// <summary>
    /// Method is used to update the tags for database forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> UpdateTagsAsync(DatabaseFormTagsDto dto)
    {

        var dbforms = _databaseFormRepository.AsNoTracking().Where(w => w.StudioForm.StudioId == dto.StudioId && w.CreatedAt.Date == dto.CreateedAtDate).ToList();

        if (dbforms != null && dbforms.Count > 0)
        {

            foreach (var dbform in dbforms)
            {
                dbform.TagsIds = dto.TagsIdsForUpdate;
                await _databaseFormRepository.UpdateAsync(dbform);
            }
        }
        await _unitOfWork.CommitAsync();
        ClearCache();

        return await new Result().SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Method is used to get the list of database forms for TV screen.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> TVScreen(TVScreenDto dto)
    {
        var result = new Result();
        try
        {
            DateTime? _fromDate = DateTime.ParseExact(dto.StartDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
            DateTime? _toDate = DateTime.ParseExact(dto.EndDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                SqlCommand cmd = new SqlCommand("sp_TVScreen", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SubmissionUserIds", !string.IsNullOrEmpty(dto.UserIds) ? dto.UserIds : DBNull.Value);

                cmd.Parameters.AddWithValue("@SubmissionStartDate", _fromDate.HasValue ? _fromDate.Value : DBNull.Value);


                cmd.Parameters.AddWithValue("@SubmissionEndDate", _toDate.HasValue ? _toDate.Value : DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                conn.Close();
            }
            var list = new IdNameValueListDto();

            list.ReviewUsers = ds.Tables[0].ToDynamic();
            list.DatabaseFormSubmission = ds.Tables[1].ToDynamic();
            list.StudioFormSubmissiont = ds.Tables[2].ToDynamic();
            result = await new Result().SetDataAsync(list);

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            return await Task.FromResult(await result.SetErrorAsync(ex.Message));
        }
    }

    /// <summary>
    /// Method is used to get the list of database forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(DatabaseFormFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new DatabaseFormFilterDto();

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.Brand)
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new DatabaseFormListDto()
        {
            Id = s.Id,
            StudioName = s.StudioForm.Studio.BrandName,
            BrandName = s.Brand.BrandName,
            DatabaseFormTitle = s.DatabaseFormTitle,
            PrimaryImage = _databaseFormImagesRepository.AsNoTracking().Where(w => w.DatabaseFormId == s.Id).OrderBy(o => o.ImageName).FirstOrDefault().ImageLink,
            UserId = s.UserId.Value,
            UserName = s.User.Name,
            SKU = s.SKU,
            Quantity = s.Quantity,
            GenderId = s.GenderId,
            GenderText = s.Gender.BrandName,
            ConditionName = s.Condition.BrandName,
            CategoryName = s.Category.BrandName,
            IsImportToLinnworks = s.IsImportToLinnworks,
            DatabaseFormStatus = s.DatabaseFormStatus.Humanize(LetterCasing.Title),
            ReviewedStatus = s.IsReview ? "Reviewed" : "Not Reviewed",
            ReviewedBy = s.ReviewBy.Name,
            ReviewTime = s.ReviewTime,
            CompletedBy = s.CompletedBy.Name,
            CompletedTime = s.CompletedTime,
            CreatedAt = s.CreatedAt,
            Tags = s.TagsIds,
            Price = s.Price,
            SizeStandardDeviations = s.SizeStandardDeviations,
            BrandTags = s.BrandId.HasValue ? s.BrandId.Value.ToString() : "",
            IsSkuImportedToLinnworks = s.StudioForm.IsSkuImportedToLinnworks,
            SkuBinRack = s.StudioForm.SkuBinRack,
            IsSkuReadyToList = s.IsSkuReadyToList,
        });

        var result = await new Result().SetPagingAsync(filter, data.Count());

        result.Data = data.ToPaged(result.Paging.Page, result.Paging.Size).ToList();
        var selectedData = result.Data as List<DatabaseFormListDto>;
        if (selectedData != null)
        {
            foreach (var item in selectedData)
            {
                if (!string.IsNullOrEmpty(item.BrandTags))
                {
                    item.BrandTags = string.Join(",", _brandTagsAdminService.GetTagsByBrandId(Guid.Parse(item.BrandTags)).Result);
                }
            }
            result.Data = selectedData;
        }

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Method is used to remove the images from the database and AWS S3 bucket.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> RemoveImageryAdditionsImages(DatabaseFormFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new DatabaseFormFilterDto();

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();
        var databaseForms = await query.ToListAsync();
        bool isImageDelete = false;
        Guid databaseFormId = Guid.NewGuid();

        foreach (var item in databaseForms)
        {
            databaseFormId = item.Id;
            await RemoveImageryAdditionsImagesById(item.Id);

            isImageDelete = true;
        }

        string folderName = GetFolderName(databaseFormId);
        string directoryName = "EditedFiles/" + folderName;
        var imaginaryAddition = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key).Where(m => m.Contains("_Part_")).ToList();
        foreach (var imageFile in imaginaryAddition)
        {
            await _awsStore.DeleteImage(imageFile, _awsSettings);
            isImageDelete = true;
        }

        return await new Result().SetSuccessAsync(isImageDelete ? "Images deleted successfully." : "Images not found");
    }

    /// <summary>
    /// Method is used to remove the images from the database and AWS S3 bucket.
    /// </summary>
    /// <param name="DatabaseFormId"></param>
    /// <returns></returns>
    public async Task<Result> RemoveImageryAdditionsImagesById(Guid DatabaseFormId)
    {

        var imagesList = _databaseFormImagesRepository.AsNoTracking().Where(x => x.DatabaseFormId == DatabaseFormId
            && x.DatabaseFormImagesType == DatabaseFormImagesType.ImageryAdditions).ToList();

        bool isImageDelete = false;

        foreach (var image in imagesList)
        {
            string[] splitURL = image.ImageLink.Split("/");
            string folderName = splitURL[splitURL.Length - 2];
            string fileName2 = splitURL[splitURL.Length - 1];

            var deleteFileName = Path.Combine("EditedFiles", folderName, fileName2);

            await _awsStore.DeleteImage(deleteFileName, _awsSettings);
            await _databaseFormImagesRepository.DeleteAsync(image.Id);
            if (!isImageDelete)
                isImageDelete = true;
        }

        if (isImageDelete)
        {
            _unitOfWork.Commit();
            ClearCache();
        }

        return await new Result().SetSuccessAsync(isImageDelete ? "Images deleted successfully." : "Images not found");
    }

    /// <summary>
    /// Method is getting original and edited images count
    /// </summary>
    /// <param name="folderName"></param>
    /// <param name="updateToDatabase"></param>
    /// <returns></returns>
    private int PercentageCalculate(string folderName, bool updateToDatabase = true)
    {
        int totalImagesCount = 0;
        int editableImagesCount = 0;
        string directoryName = "files/" + folderName;
        var originalImages = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();
        if (originalImages.Count != 0)
            totalImagesCount = originalImages.Count;

        string editableDirectoryName = "EditedFiles/" + folderName;
        var editableImages = _awsStore.GetFiles(editableDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();

        if (editableImages.Count != 0)
            editableImagesCount = editableImages.Count;


        int percentComplete = 0;

        if (editableImagesCount > 0 && totalImagesCount > 0)
        {
            percentComplete = (int)Math.Round((double)(100 * editableImagesCount) / totalImagesCount);
            if (percentComplete < 0)
                percentComplete = 0;
            else if (percentComplete > 100)
                percentComplete = 100;
        }

        if (updateToDatabase)
        {
            var progressBarData = _progressBarRepository.AsNoTracking().FirstOrDefault(x => x.FolderName.ToLower() == folderName.ToLower());
            if (progressBarData == null)
            {
                _progressBarRepository.Add(new ProgressBarDetail()
                {
                    FolderName = folderName,
                    CompletedPercentage = percentComplete
                });
            }
            else
            {
                progressBarData.CompletedPercentage = percentComplete;
                _progressBarRepository.Update(progressBarData);
            }
            _unitOfWork.Commit();
            ClearCache();
        }

        return percentComplete;
    }

    /// <summary>
    /// Method is getting original and edited images count
    /// </summary>
    /// <param name="folderName">studio name and date</param>
    /// <returns>original and edited images counts</returns>
    private string GetOriginalAndEditedImagesCount(string folderName)
    {
        string directoryName = "files/" + folderName;
        var originalImages = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();


        string editableDirectoryName = "EditedFiles/" + folderName;
        var editableImages = _awsStore.GetFiles(editableDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();
        string imagesCounts = string.Format("Original Images: {0},Edited Images: {1}", originalImages.Count, editableImages.Count);

        return imagesCounts;
    }

    public async Task<Result> ProgressBarForAIImages(DatabaseFormFilterDto dto)
    {
        var result = new Result();
        try
        {
            var filter = dto ?? new DatabaseFormFilterDto();
            var query = _databaseFormRepository.AsNoTracking()
                .Include(i => i.StudioForm)
                .Include(i => i.StudioForm.Studio)
                .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();
            query = new DatabaseFormFilter(query, filter).FilteredQuery();
            query = new DatabaseFormListOrder(query, filter).OrderByQuery();
            List<string> dbformguid = query.Select(m => m.Id.ToString()).ToList();
            var aidata = _aisteticDataRepository.AsNoTracking().Where(m => dbformguid.Contains(m.DatabaseFormId.ToString())).ToList();
            int totalCount = dbformguid.Count;
            int completeCount = aidata.Where(m => !string.IsNullOrEmpty(m.AnnotatedImg)).Select(m => m.DatabaseFormId).Distinct().Count();
            double progress = Math.Ceiling(totalCount > 0 ? (completeCount * 1.0 / totalCount) * 100 : 0);
            result.Data = progress > 100 ? 100 : progress;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }

        return await Task.FromResult(result);
    }

    public async Task<Result> ProgressBarForImageEnhancements(
        DatabaseFormFilterDto dto)
    {
        var result = new Result();

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive)
            .AsQueryable();

        query = new DatabaseFormFilter(query, dto).FilteredQuery();
        query = new DatabaseFormListOrder(query, dto).OrderByQuery();

        List<string> databaseFormIds = query
            .Select(m => m.Id.ToString())
            .ToList();

        int databaseFormIdsCount = databaseFormIds.Count;

        var expectedEnhancedImagesPerForm = await _imageProcessingSettingRepository
            .AsNoTracking()
            .Where(x => x.ImageType == ImageTypeEnum.EnhanceImage
                && x.ShouldEnhance
                && x.IsActive)
            .CountAsync();

        var actualEnhancedImages = 0;
        if (databaseFormIdsCount > 0)
        {
            actualEnhancedImages = await _databaseFormImagesRepository
                .AsNoTracking()
                .Where(dfi => databaseFormIds.Contains(dfi.DatabaseFormId.ToString())
                    && dfi.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage)
                .CountAsync();
        }

        int expectedTotalImages = expectedEnhancedImagesPerForm * databaseFormIdsCount;

        double progress = 0;
        if (expectedTotalImages > 0)
        {
            progress = Math.Ceiling((actualEnhancedImages * 1.0 / expectedTotalImages) * 100);
        }

        result.Data = progress > 100 ? 100 : progress;
        return result;
    }

    /// <summary>
    /// Get Progress of all the database forms by folder name
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public async Task<Result> ProgressBarByFolderNameAsync(Guid userId, Guid studioId, string date)
    {
        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
        var studiofromDetail = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                                           && w.CreatedAt.Date == _date)
            .Select(s => new { studioId = s.StudioForm.StudioId, CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy") }).FirstOrDefault();


        var studioName = _lookUpRepository.AsNoTracking().FirstOrDefault(w => w.Id == studiofromDetail.studioId).BrandName;
        string folderName = studioName + "_" + studiofromDetail.CreatedDate;

        var result = await new Result().SetSuccessAsync();

        result.Data = PercentageCalculate(folderName);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Method is getting original and edited images count
    /// </summary>
    /// <param name="userId">Current login user id</param>
    /// <param name="studioId">studio id</param>
    /// <param name="date">date when first time created studio</param>
    /// <returns>original and edited images counts</returns>
    public async Task<Result> ImagesCountsAsync(Guid userId, Guid studioId, string date)
    {
        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
        var studiofromDetail = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                                           && w.CreatedAt.Date == _date)
            .Select(s => new { studioId = s.StudioForm.StudioId, CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy") }).FirstOrDefault();


        var studioName = _lookUpRepository.AsNoTracking().FirstOrDefault(w => w.Id == studiofromDetail.studioId).BrandName;
        string folderName = studioName + "_" + studiofromDetail.CreatedDate;

        var result = await new Result().SetSuccessAsync();

        result.Data = GetOriginalAndEditedImagesCount(folderName);

        return await new Result().SetDataAsync(result);
    }

    /// <summary>
    /// Get Progress of all the database forms
    /// </summary>
    /// <returns></returns>
    public async Task<Result> ProgressAsync()
    {
        var studiofromDetails = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => !w.StudioForm.IsDelete && w.StudioForm.IsActive)
            .GroupBy(g => new
            {
                g.StudioForm.Studio.Id,
                g.StudioForm.Studio.BrandName,
                g.CreatedAt.Date,
            })
            .Select(s => new { studioId = s.Key.Id, brandName = s.Key.BrandName, CreatedDate = s.Key.Date.ToString("dd-MM-yyyy") }).ToList();

        foreach (var studioForm in studiofromDetails)
        {
            string folderName = studioForm.brandName + "_" + studioForm.CreatedDate;
            PercentageCalculate(folderName);
        }
        return await new Result().SetSuccessAsync("Progress successfully.");

    }

    /// <summary>
    /// Get Previous and Next DatabaseForm Ids
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetPreviousNextDatabaseForms(DatabaseFormFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new DatabaseFormFilterDto();
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var mappedUsers = await _adminUserService.GetMappedUsersAsync(loggedInUserId);
        var query = _databaseFormRepository.AsNoTracking()
            .Where(w => isAdministrator || mappedUsers.Contains(w.CreatedById) && !w.IsDelete).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => s.Id).ToList();

        var result = await new Result().SetSuccessAsync();

        result.Data = data;

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete DatabaseForm
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _databaseFormDeleteValidator.ValidateResultAsync(dto?.Ids);
        if (!result.Success) return result;

        foreach (var id in dto.Ids)
        {
            var entity = _databaseFormRepository.AsNoTracking().Where(w => w.Id == id).FirstOrDefault();
            entity.IsDelete = true;
            await _databaseFormRepository.UpdateAsync(entity);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result().SetSuccessAsync(Messages.RecordDelete, dto.Ids.Count);
    }

    /// <summary>
    /// Get DatabaseForm by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var databaseFormEditDto = new DatabaseFormEditDto();

        if (id == Guid.Empty)
        {
            return await new Result().SetDataAsync(databaseFormEditDto);
        }

        var entity = await _databaseFormRepository
            .AsNoTracking()
            .Include(i => i.StudioForm)
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDelete && s.IsActive);

        if (entity == null)
            return await new Result().SetErrorAsync(Messages.RecordNotFound);

        databaseFormEditDto = _mapper.Map<DatabaseFormEditDto>(entity);
        
        databaseFormEditDto.StudioId = entity.StudioForm.StudioId;

        databaseFormEditDto.KeyValueForDescription = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(databaseFormEditDto.DescriptionLabelIds))
        {
            var data = databaseFormEditDto.DescriptionLabelIds.Split(',');

            foreach (var d in data)
            {
                var desc = _descriptionLabelRepository.GetById(new Guid(d));
                if (desc != null)
                {
                    databaseFormEditDto.KeyValueForDescription.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(desc.Id),
                        Value = Convert.ToString(desc.DescriptionLabelName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(databaseFormEditDto.DescriptionLabel))
        {
            var result = databaseFormEditDto.DescriptionLabel.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                databaseFormEditDto.KeyValueForDescription.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            databaseFormEditDto.DescriptionLabel = string.Empty;
        }

        databaseFormEditDto.KeyValueForConditionComment = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(databaseFormEditDto.ConditionCommentIds))
        {
            var data = databaseFormEditDto.ConditionCommentIds.Split(',');

            foreach (var d in data)
            {
                var comments = _conditionCommentRepository.GetById(new Guid(d));
                if (comments != null)
                {
                    databaseFormEditDto.KeyValueForConditionComment.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(comments.Id),
                        Value = Convert.ToString(comments.ConditionCommentName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(databaseFormEditDto.AdditionalConditionRemark))
        {
            var result = databaseFormEditDto.AdditionalConditionRemark.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                databaseFormEditDto.KeyValueForConditionComment.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;

            }

            databaseFormEditDto.AdditionalConditionRemark = string.Empty;
        }
        databaseFormEditDto.KeyValueForNotes = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(databaseFormEditDto.NotesIds))
        {
            var data = databaseFormEditDto.NotesIds.Split(',');

            foreach (var d in data)
            {
                var note = _notesRepository.GetById(new Guid(d));
                if (note != null)
                {
                    databaseFormEditDto.KeyValueForNotes.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(note.Id),
                        Value = Convert.ToString(note.NoteName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(databaseFormEditDto.Notes))
        {
            var result = databaseFormEditDto.Notes.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                databaseFormEditDto.KeyValueForNotes.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            databaseFormEditDto.Notes = string.Empty;
        }


        databaseFormEditDto.CategoryOptions = new List<DatabaseFormCategoryOptionEditDto>();
        var categoryOptions = _databaseFormCategoryOptionDetailRepository.AsNoTracking()
            .Include(i => i.CategoryOption).OrderBy(x => x.CategoryOption.ShortOrder)
            .Where(w => w.DatabaseFormId == databaseFormEditDto.Id).ToList();

        if (categoryOptions.Count > 0)
        {
            foreach (var item in categoryOptions)
            {
                var databaseCategoryOption = new DatabaseFormCategoryOptionEditDto()
                {
                    Id = item.Id,
                    CategoryOptionId = item.CategoryOptionId,
                    CategoryOptionName = item.CategoryOption.CategoryOptionName,
                    CategoryOptionValue = item.CategoryOptionValue,
                    StandardDeviations = item.StandardDeviations,
                    IsAiData = item.IsAIData
                };

                databaseFormEditDto.CategoryOptions.Add(databaseCategoryOption);
            }
        }
        databaseFormEditDto.BrandTags = databaseFormEditDto.BrandId.HasValue ? await _brandTagsAdminService.GetTagsByBrandId(databaseFormEditDto.BrandId.Value) : new List<string>();
        databaseFormEditDto.EbayPricing = await GetEbayPricing(databaseFormEditDto.BrandId, databaseFormEditDto.GenderId, databaseFormEditDto.EbayCategoryId, databaseFormEditDto.Id);
        databaseFormEditDto.AisteticData = await _aisteticDataRepository.Get().FirstOrDefaultAsync(m => m.DatabaseFormId == id);
        if (databaseFormEditDto.AisteticData == null)
        {
            databaseFormEditDto.AisteticData = new AisteticData
            {
                EbayCategory = string.Empty,
                Accents = string.Empty,
                Brand = string.Empty,
                Category = string.Empty,
                Closure = string.Empty,
                FabricType = string.Empty,
                Features = string.Empty,
                Fit = string.Empty,
                Gender = string.Empty,
                ItemType = string.Empty,
                Material = string.Empty,
                Model = string.Empty,
                Neckline = string.Empty,
                Pattern = string.Empty,
                SleeveLength = string.Empty,
                ShoeShaftStyle = string.Empty,
                ToeShape = string.Empty,
                Style = string.Empty
            };
        }

        return await new Result().SetDataAsync(databaseFormEditDto);
    }

    /// <summary>
    /// Check for duplicates in array
    /// </summary>
    /// <param name="array"></param>
    /// <returns></returns>
    private static bool CheckforDuplicates(string[] array)
    {
        var duplicates = array
            .GroupBy(p => p)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);


        return (duplicates.Any());

    }

    /// <summary>
    /// Get Ebay Pricing
    /// </summary>
    /// <param name="brandId"></param>
    /// <param name="genderId"></param>
    /// <param name="ebayCategoryId"></param>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public async Task<EbayPricingDto> GetEbayPricing(Guid? brandId, Guid? genderId, Guid? ebayCategoryId, Guid databaseFormId)
    {
        EbayPricingDto ebayPricing = new();

        ebayPricing = _memoryCache.Get<EbayPricingDto>($"EBAY_{brandId}_{genderId}_{ebayCategoryId}");
        if (ebayPricing == null)
        {
            ebayPricing = new EbayPricingDto();

            var aisteticData = await _aisteticDataRepository.Get().FirstOrDefaultAsync(m => m.DatabaseFormId == databaseFormId);

            string gender = string.Empty;
            if (genderId.HasValue)
            {
                gender = _lookUpRepository.GetById(genderId.Value)?.BrandName;
            }
            else
            {
                gender = aisteticData?.Gender;
            }

            string brand = string.Empty;
            if (brandId.HasValue)
            {
                brand = _lookUpRepository.GetById(brandId.Value)?.BrandName;
            }
            else
            {
                brand = aisteticData?.Brand;
            }

            string ebayId = string.Empty;
            if (ebayCategoryId.HasValue)
            {
                ebayId = _ebayCategoryRepository.GetById(ebayCategoryId.Value)?.EbayCategoryCode;
            }
            else if (aisteticData != null)
            {
                ebayId = (await _ebayCategoryRepository.Get().FirstOrDefaultAsync(m => m.EbayCategoryName == aisteticData.EbayCategory))?.EbayCategoryCode;
            }

            if (gender?.ToUpper() == "WOMENS")
            {
                gender = "Women";

            }
            else if (gender?.ToUpper() == "MENS")
            {
                gender = "Men";
            }

            DataSet ds = new();
            using (SqlConnection conn = new(_connectionStringSettings.EbayDataConnection))
            {
                SqlCommand cmd1 = new("dbo.GetPriceRange", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd1.Parameters.AddWithValue("@DepartMent", gender);
                cmd1.Parameters.AddWithValue("@CategoryId", ebayId);
                cmd1.Parameters.AddWithValue("@Brand", brand);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd1;
                da.Fill(ds);

                conn.Close();
            }
            DataTable data = ds.Tables[0];

            ebayPricing.AvgPrice = Convert.ToDecimal(data.Rows[0]["AvgPrice"]);
            ebayPricing.MedianPrice = Convert.ToDecimal(data.Rows[0]["MedPrice"]);
            ebayPricing.LowRange = Convert.ToDecimal(data.Rows[0]["LowRange"]);
            ebayPricing.HighRange = Convert.ToDecimal(data.Rows[0]["HighRange"]);
            ebayPricing.WeeklyItemCount = Convert.ToInt32(data.Rows[0]["WeeklyItemCount"]);
            ebayPricing.TotalItemCount = Convert.ToInt32(data.Rows[0]["TotalItemCount"]);
            _memoryCache.Set($"EBAY_{brandId}_{genderId}_{ebayCategoryId}", ebayPricing, TimeSpan.FromMinutes(30));
        }

        return ebayPricing;
    }

    /// <summary>
    /// Check for duplicates in description label
    /// </summary>
    /// <param name="descriptionLabelIds"></param>
    /// <param name="descriptionLabelStr"></param>
    /// <returns></returns>
    private bool CheckDuplicatesForDescriptionLabel(string descriptionLabelIds, string descriptionLabelStr)
    {
        if (!string.IsNullOrEmpty(descriptionLabelIds))
        {
            var descData = descriptionLabelIds.Split(',');

            foreach (var desc in descData)
            {
                var description = _descriptionLabelRepository.GetById(new Guid(desc));
                if (description != null)
                {
                    if (string.IsNullOrEmpty(descriptionLabelStr))
                        descriptionLabelStr = description.DescriptionLabelName;
                    else
                        descriptionLabelStr = new StringBuilder(descriptionLabelStr).Append('|').Append(description.DescriptionLabelName).ToString();

                }
            }
        }

        if (!string.IsNullOrEmpty(descriptionLabelStr))
        {
            var desc = descriptionLabelStr.ToLower().Split('|');
            return CheckforDuplicates(desc);
        }
        return false;
    }


    /// <summary>
    /// Check for duplicates in notes
    /// </summary>
    /// <param name="notesIds"></param>
    /// <param name="notesLabelStr"></param>
    /// <returns></returns>
    private bool CheckDuplicatesForNotes(string notesIds, string notesLabelStr)
    {
        if (!string.IsNullOrEmpty(notesIds))
        {
            var notesdata = notesIds.Split(',');

            foreach (var note in notesdata)
            {
                var notes = _notesRepository.GetById(new Guid(note));
                if (notes != null)
                {
                    if (string.IsNullOrEmpty(notesLabelStr))
                        notesLabelStr = notes.NoteName;
                    else
                        notesLabelStr = new StringBuilder(notesLabelStr).Append('|').Append(notes.NoteName).ToString();

                }
            }
        }

        if (!string.IsNullOrEmpty(notesLabelStr))
        {
            var noteslist = notesLabelStr.ToLower().Split('|');
            return CheckforDuplicates(noteslist);

        }
        return false;
    }

    /// <summary>
    /// Check for duplicates in condition comment
    /// </summary>
    /// <param name="conditionCommentIds"></param>
    /// <param name="conditionCommentStr"></param>
    /// <returns></returns>
    private bool CheckDuplicatesForConditionComment(string conditionCommentIds, string conditionCommentStr)
    {
        if (!string.IsNullOrEmpty(conditionCommentIds))
        {
            var conditionCommentData = conditionCommentIds.Split(',');

            foreach (var conditionComment in conditionCommentData)
            {
                var conditionComments = _conditionCommentRepository.GetById(new Guid(conditionComment));
                if (conditionComments != null)
                {
                    if (string.IsNullOrEmpty(conditionCommentStr))
                        conditionCommentStr = conditionComments.ConditionCommentName;
                    else
                        conditionCommentStr = new StringBuilder(conditionCommentStr).Append('|').Append(conditionComments.ConditionCommentName).ToString();

                }
            }
        }

        if (!string.IsNullOrEmpty(conditionCommentStr))
        {
            var conditionCommentList = conditionCommentStr.ToLower().Split('|');
            return CheckforDuplicates(conditionCommentList);

        }

        return false;
    }

    /// <summary>
    /// Edit database form
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(DatabaseFormEditDto dto, IHeaderDictionary header)
    {
        try
        {
            dto ??= new DatabaseFormEditDto();

            var result = await _databaseFormEditValidator.ValidateResultAsync(dto);
            if (!result.Success)
            {
                return result;
            }
            string descriptionLabelStr = dto.DescriptionLabel;
            if (CheckDuplicatesForNotes(dto.DescriptionLabelIds, descriptionLabelStr))
                return await new Result().SetErrorAsync("Duplicate value in Description Label");

            string notesLabelStr = dto.Notes;
            if (CheckDuplicatesForNotes(dto.NotesIds, notesLabelStr))
                return await new Result().SetErrorAsync("Duplicate value in Notes Label");

            string conditionCommentStr = dto.AdditionalConditionRemark;
            if (CheckDuplicatesForConditionComment(dto.ConditionCommentIds, conditionCommentStr))
                return await new Result().SetErrorAsync("Duplicate value in .Condition Comment");


            var entity = await _databaseFormRepository.AsNoTracking().FirstAsync(s => s.Id == dto.Id);

            _mapper.Map(dto, entity);

            entity.DatabaseFormStatus = DatabaseFormStatus.Completed;
            entity.CompletedTime = DateTime.Now;
            entity.CompletedById = DeserializeToken.GetLoggedInUserId(header);
            entity.OtherMaterial = !string.IsNullOrEmpty(entity.OtherMaterial) ? entity.OtherMaterial : null;
            entity.SizeStandardDeviations = null;

            JArray sureSizes = new JArray();
            if (entity.SizeId.HasValue && entity.GenderId.HasValue && entity.EbayCategoryId.HasValue)
            {
                string currentSize = (await _sizeRepository.AsNoTracking().FirstAsync(s => s.Id == entity.SizeId.Value))?.SizeName;

                SizeSuggestionDto sizeSuggestionDto = new SizeSuggestionDto();
                sizeSuggestionDto.Gender = entity.GenderId.Value.ToString();
                sizeSuggestionDto.EbayCategoryId = entity.EbayCategoryId.Value.ToString();
                sizeSuggestionDto.DatabaseformId = dto.Id;

                if (dto.CategoryOptions != null)
                {
                    foreach (var item in dto.CategoryOptions)
                    {
                        item.CategoryOptionName = (await _categoryOptionRepository.AsNoTracking().FirstAsync(m => m.Id == item.CategoryOptionId)).CategoryOptionName;
                    }

                    var serializerSettings = new JsonSerializerSettings();
                    serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();

                    string jsonstring = JsonConvert.SerializeObject(dto.CategoryOptions, serializerSettings);
                    sizeSuggestionDto.CategoryOptions = JArray.Parse(jsonstring);
                }

                var sizeSuggestion = await GetSizeSuggestions(sizeSuggestionDto);
                if (sizeSuggestion.Data != null)
                {
                    JArray suggstedSizes = JArray.FromObject(sizeSuggestion.Data);
                    if (suggstedSizes?.Count > 0)
                    {
                        var selectedSuggestion = suggstedSizes.FirstOrDefault(m => m["Size"].ToString().ToLower() == currentSize.ToLower());
                        decimal percentage = Convert.ToDecimal(selectedSuggestion?["AccuracyPercentage"]);
                        if (percentage < 5)
                        {
                            entity.SizeStandardDeviations = "R";
                        }
                        else if (percentage < 15)
                        {
                            entity.SizeStandardDeviations = "O";
                        }
                        else
                        {
                            entity.SizeStandardDeviations = "G";
                        }
                    }
                }

                var sureSizeResult = await GetSureSizing(entity.GenderId.Value.ToString(), entity.EbayCategoryId.Value.ToString(), entity.SizeId.ToString(), dto.Id.ToString());

                if (sureSizeResult != null && sureSizeResult.Data != null)
                {

                    sureSizes = JArray.FromObject(sureSizeResult.Data);
                }
            }

            await _databaseFormRepository.UpdateAsync(entity);
            await _unitOfWork.CommitAsync();
            var categoryOptionsDelete = _databaseFormCategoryOptionDetailRepository.AsNoTracking().Where(s => s.DatabaseFormId == dto.Id).ToList();
            foreach (var category in categoryOptionsDelete)
            {
                await _databaseFormCategoryOptionDetailRepository.DeleteAsync(category.Id);
            }
            foreach (var item in dto.CategoryOptions)
            {
                var findDatabaseCategoryOption = _databaseFormCategoryOptionDetailRepository.AsNoTracking().FirstOrDefault(s => s.DatabaseFormId == dto.Id && s.Id == item.Id);

                if (findDatabaseCategoryOption != null)
                {
                    findDatabaseCategoryOption.CategoryOptionValue = item.CategoryOptionValue;
                    if (sureSizes.Count > 0)
                    {
                        string optionsText = await GetCategoryOptionName(item.CategoryOptionId);
                        if (!string.IsNullOrEmpty(optionsText) && sureSizes[0][optionsText] != null)
                        {
                            double sureSizeValue = Convert.ToDouble(sureSizes[0][optionsText]);
                            double resultSureSizeValue = 0;
                            if (double.TryParse(item.CategoryOptionValue, out resultSureSizeValue))
                            {
                                double resultValue = resultSureSizeValue - sureSizeValue;
                                if (resultValue < 0)
                                {
                                    resultValue = resultValue * -1;
                                }

                                if (resultValue <= 1)
                                {
                                    findDatabaseCategoryOption.StandardDeviations = "G";
                                }
                                else if (resultValue > 1 && resultValue <= 2)
                                {
                                    findDatabaseCategoryOption.StandardDeviations = "O";
                                }
                                else
                                {
                                    findDatabaseCategoryOption.StandardDeviations = "R";

                                }
                            }
                        }
                    }

                    await _databaseFormCategoryOptionDetailRepository.UpdateAsync(findDatabaseCategoryOption);
                }
                else
                {
                    var databaseCategoryOption = new DatabaseFormCategoryOptionDetail()
                    {
                        DatabaseFormId = entity.Id,
                        CategoryOptionId = item.CategoryOptionId,
                        CategoryOptionValue = item.CategoryOptionValue,
                        CreatedById = DeserializeToken.GetLoggedInUserId(header)
                    };

                    if (sureSizes.Count > 0)
                    {
                        string optionsText = await GetCategoryOptionName(item.CategoryOptionId);
                        if (!string.IsNullOrEmpty(optionsText) && sureSizes[0][optionsText] != null)
                        {
                            double sureSizeValue = Convert.ToDouble(sureSizes[0][optionsText]);
                            double resultSureSizeValue = 0;
                            if (double.TryParse(item.CategoryOptionValue, out resultSureSizeValue))
                            {
                                double resultValue = resultSureSizeValue - sureSizeValue;
                                if (resultValue < 0)
                                {
                                    resultValue = resultValue * -1;
                                }

                                if (resultValue <= 1)
                                {
                                    databaseCategoryOption.StandardDeviations = "G";
                                }
                                else if (resultValue > 1 && resultValue <= 2)
                                {
                                    databaseCategoryOption.StandardDeviations = "O";
                                }
                                else
                                {
                                    databaseCategoryOption.StandardDeviations = "R";

                                }
                            }
                        }
                    }
                    await _databaseFormCategoryOptionDetailRepository.AddAsync(databaseCategoryOption);
                }
            }

            var timeEntity = new DatabaseFormTimeManagement()
            {
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                DatabaseFormId = dto.Id,
                CreatedById = DeserializeToken.GetLoggedInUserId(header)
            };
            await _databaseFormTimeManagementRepository.AddAsync(timeEntity);
            await _unitOfWork.CommitAsync();

            await result.SetIdAsync(entity.Id);
            await result.SetSuccessAsync(Messages.RecordSaved);
            return result;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Generate Imaginary Images from Database Form
    /// </summary>
    /// <param name="databaseForms"></param>
    /// <returns></returns>
    public async Task GenerateImaginaryImagesFromDatabaseForm(List<DatabaseForm> databaseForms)
    {
        List<string> dbFormsIds = new();
        foreach (var databaseForm in databaseForms)
        {
            var imageryImageCount = _databaseFormImagesRepository.AsNoTracking().Count(m => m.DatabaseFormImagesType == DatabaseFormImagesType.ImageryAdditions && m.DatabaseFormId == databaseForm.Id);
            if (imageryImageCount < 4)
            {

                var databaseImages = await _databaseFormImagesRepository
                    .AsNoTracking().Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.ImageryAdditions && m.DatabaseFormId == databaseForm.Id && !m.ImageLink.Contains("_Part_"))
                    .OrderBy(m => m.ImageLink)
                    .Take(2 - (imageryImageCount / 2))
                    .ToListAsync();

                foreach (var item in databaseImages)
                {
                    dbFormsIds.Add(databaseForm.Id.ToString());
                    await SentImageryAdditionRequestToQueue(item.ImageLink, databaseForm.Id.ToString(), databaseForm.CreatedById.ToString());
                }
            }
        }

        if (dbFormsIds.Count > 0)
        {
            string xml = JsonConvert.DeserializeXmlNode(JsonConvert.SerializeObject(new { dbFormsIds }), "DataList").OuterXml;
            using (SqlConnection conn = new(_connectionStringSettings.Connection))
            {
                string query = "dbo.UpdateImaginaryAdditionCount";
                SqlCommand cmd1 = new(query, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd1.Parameters.AddWithValue("@dbFormIds", xml);
                conn.Open();
                cmd1.ExecuteNonQuery();
                conn.Close();
            }
        }
    }

    /// <summary>
    /// Generate Imaginary Images
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> GenerateImaginaryImages(DatabaseFormFilterDto dto)
    {
        var result = new Result();
        var filter = dto ?? new DatabaseFormFilterDto();

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();
        var databaseForms = await query.ToListAsync();
        await GenerateImaginaryImagesFromDatabaseForm(databaseForms);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Start AI Generation Process by Id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="priortyQueue"></param>
    /// <returns></returns>
    public async Task<Result> StartAIGenerationProcessById(Guid id, bool priortyQueue = false)
    {
        var imageResult = await SendImagesToAIstetic(id, null, false, priortyQueue);
        bool anyimageFoundtoProcess = false;
        if (!anyimageFoundtoProcess)
        {
            anyimageFoundtoProcess = (bool)imageResult.Data;
        }

        if (!anyimageFoundtoProcess)
        {
            List<string> databaseids = new List<string>() { id.ToString() };
            await UpdateAIstetic(databaseids);
        }

        var result = new Result();
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Start AI Generation Process
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> StartAIGenerationProcess(DatabaseFormFilterDto dto)
    {
        var result = new Result();
        var filter = dto ?? new DatabaseFormFilterDto();

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();
        var databaseForms = await query.ToListAsync();
        bool anyimageFoundtoProcess = false;
        foreach (var item in databaseForms)
        {
            var imageResult = await SendImagesToAIstetic(item.Id, null, false);
            if (!anyimageFoundtoProcess)
            {
                anyimageFoundtoProcess = (bool)imageResult.Data;
            }
        }

        if (!anyimageFoundtoProcess)
        {
            List<string> databaseids = databaseForms.Select(m => m.Id.ToString()).ToList();
            await UpdateAIstetic(databaseids);
        }

        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    public async Task<Result> RemoveImageEnhancement(DatabaseFormFilterDto dto)
    {
        var result = new Result();
        var filter = dto ?? new DatabaseFormFilterDto();
        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();
        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();
        var databaseForms = await query.ToListAsync();
        bool needToSave = false;
        foreach (var item in databaseForms)
        {
            var removeImageResult = await RemoveImageEnhancementById(item.Id);
            if (removeImageResult.Success)
            {
                needToSave = true;
            }
        }
        if (needToSave)
        {
            await _unitOfWork.CommitAsync();
        }
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    public async Task<Result> RemoveImageEnhancementById(Guid id)
    {
        var databaseFormImages = await _databaseFormImagesRepository.AsNoTracking().Where(m => m.DatabaseFormId == id).ToListAsync();
        if (databaseFormImages.Any(m => m.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage))
        {
            bool needToSave = false;
            foreach (var image in databaseFormImages)
            {
                if (image.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage)
                {
                    // Remove the enhanced image
                    await _databaseFormImagesRepository.DeleteAsync(image.Id);
                    needToSave = true;
                }
            }
            if (needToSave)
            {
                await this._unitOfWork.CommitAsync();
                return await new Result().SetSuccessAsync(Messages.RecordDelete);
            }
            else
            {
                return await new Result().SetErrorAsync(Messages.RecordNotFound);
            }
        }
        else
        {
            return await new Result().SetErrorAsync(Messages.RecordNotFound);
        }
    }

    public async Task<Result> StartImageEnhancementProcessById(Guid id)
    {
        var result = new Result();
        // Retrieve ImageProcessingSettings where ShouldEnhance = true
        var imageProcessingSettings = _imageProcessingSettingRepository.AsNoTracking().Include(m => m.ImageProcessingModel)
            .Where(w => w.ShouldEnhance && w.IsActive)
            .ToList();
        var databaseForm = await _databaseFormRepository.GetByIdAsync(id);
        var databaseFormImages = await _databaseFormImagesRepository.AsNoTracking().Where(m => m.DatabaseFormId == id).OrderBy(m => m.ImageLink).ToListAsync();
        if (databaseFormImages.Any(m => m.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage) == false)
        {
            bool needToSave = false;
            int imageIndex = 0;
            foreach (var image in databaseFormImages)
            {
                if (!image.IsSKUReference)
                {
                    bool imagefound = await SendImageEnhancementRequestToQueue(image.ImageLink, imageProcessingSettings, imageIndex, databaseForm, image.CreatedById, 1);
                    if (imagefound)
                    {
                        needToSave = true;
                    }
                }

                imageIndex++;
            }

            if (needToSave)
            {
                await this._unitOfWork.CommitAsync();
            }
        }

        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    public async Task<Result> StartImageEnhancementProcess(DatabaseFormFilterDto dto)
    {
        var result = new Result();
        var filter = dto ?? new DatabaseFormFilterDto();

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.StudioForm.Studio)
            .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();
        var databaseForms = await query.ToListAsync();
        // Retrieve ImageProcessingSettings where ShouldEnhance = true
        var imageProcessingSettings = _imageProcessingSettingRepository.AsNoTracking().Include(m => m.ImageProcessingModel)
            .Where(w => w.ShouldEnhance && w.IsActive)
            .ToList();

        bool needToSave = false;
        foreach (var item in databaseForms)
        {
            var databaseFormImages = await _databaseFormImagesRepository.AsNoTracking().Where(m => m.DatabaseFormId == item.Id).OrderBy(m => m.ImageLink).ToListAsync();
            if (databaseFormImages.Any(m => m.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage) == false)
            {
                int imageIndex = 0;
                foreach (var image in databaseFormImages)
                {
                    bool imagefound = await SendImageEnhancementRequestToQueue(image.ImageLink, imageProcessingSettings, imageIndex, item, item.CreatedById, 5);
                    if (imagefound)
                    {
                        needToSave = true;
                    }
                    imageIndex++;
                }
            }
        }

        if (needToSave)
        {
            await _unitOfWork.CommitAsync();
        }

        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    private async Task<bool> SendImageEnhancementRequestToQueue(string imageLink, List<ImageProcessingSetting> imageProcessingSettings, int imageCount, DatabaseForm databaseForm, Guid creatdby, int priority)
    {
        try
        {
            // Check if image index exists in ImageProcessingSettings
            var imageIndex = imageCount + 1; // Assuming image index starts from 1
            var matchingImageProcessingSettings = imageProcessingSettings
                .Where(s => s.ImageNumber == imageIndex && s.ImageType == ImageTypeEnum.EnhanceImage);
            var matchingImageProcessingSetting = matchingImageProcessingSettings.FirstOrDefault(m => m.CategoryId == databaseForm.CategoryId);
            if (matchingImageProcessingSetting == null)
            {
                matchingImageProcessingSetting = imageProcessingSettings
                .FirstOrDefault(s => s.ImageNumber == imageIndex && s.ImageType == ImageTypeEnum.EnhanceImage && s.CategoryId == null);
            }

            var isentryExists = this._imageProcessQueueRepository.AsNoTracking().Any(m => m.DatabaseFormId == databaseForm.Id && (m.TaskStatus == Models.DTOs.TaskStatus.pending.ToString() || m.TaskStatus == Models.DTOs.TaskStatus.inprogress.ToString()));
            
            if (matchingImageProcessingSetting != null && !isentryExists)
            {
                // Determine whether to use original or background-removed image
                string sourceImageUrl = matchingImageProcessingSetting.SourceImageType switch
                {
                    SourceImageTypeEnum.BgRemovedImage => imageLink,
                    
                    _ => imageLink
                        .Replace("EditedFiles", "files")
                        .Replace(".jpeg", ".jpg")
                };
                
                // Create ImageEnhancementData object
                var imageEnhancementData = new ImageEnhancementData
                {
                    OriginalImageUrl = $"{_awsSettings.CloudfrontImageUrl}{sourceImageUrl}",
                    Width = _removeBackgroundSettings.Width,
                    Height = _removeBackgroundSettings.Height,
                    ImageProcessConfig = Newtonsoft.Json.JsonConvert.SerializeObject(matchingImageProcessingSetting),
                    ImageConversionApiBaseUrl = $"{_removeBackgroundSettings.EnhanceImageAddress.Trim('/')}{matchingImageProcessingSetting.ImageProcessingModel.Path}",
                    EditedImageFolderPath = $"{imageLink.Replace(".jpeg", "_enhance.jpeg")}",
                    BucketName = _awsSettings.AwsBucketName
                };

                // Insert record into ImageProcessQueue
                var imageProcessQueue = new ImageProcessQueue
                {
                    Id = Guid.NewGuid(),
                    TaskType = TaskType.imageenhancement.ToString(),
                    TaskStatus = Models.DTOs.TaskStatus.pending.ToString(),
                    RetryCount = 0,
                    TaskData = Newtonsoft.Json.JsonConvert.SerializeObject(imageEnhancementData),
                    Priority = priority,
                    CreatedById = creatdby,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    DatabaseFormId = databaseForm.Id
                };

                await _imageProcessQueueRepository.AddAsync(imageProcessQueue);
                return true;
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }

        return false;
    }

    /// <summary>
    /// Add Database Form Image
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> AddDatabaseFormImageAsync(DatabaseFormImageDto dto, IHeaderDictionary header)
    {
        try
        {

            var result = await _databaseFormImageValidator.ValidateResultAsync(dto);
            if (!result.Success)
            {
                return result;
            }
            if (dto.ImageLink == null || dto.ImageLink.Count == 0)
            {
                return await new Result().SetErrorAsync("Please select images.");
            }

            foreach (var item in dto.ImageLink)
            {
                var entity = _mapper.Map<DatabaseFormImages>(dto);
                entity.ImageLink = item;
                entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
                entity.ImageName = System.IO.Path.GetFileName(item);
                await _databaseFormImagesRepository.AddAsync(entity);
            }

            await _unitOfWork.CommitAsync();

            await result.SetSuccessAsync(Messages.RecordSaved);
            return result;

        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Create Imagery Addition
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    public async Task<Result> CreateImageryAddition(DatabaseFormImageDto dto, IHeaderDictionary header, string from)
    {
        var result = await _databaseFormImageValidator.ValidateResultAsync(dto);
        if (!result.Success)
        {
            return result;
        }
        if (dto.ImageLink == null || dto.ImageLink.Count == 0)
        {
            return await new Result().SetErrorAsync("Please select images.");
        }

        if (from?.ToUpper() == "REVIEW")
        {
            await UpdateImageReviewDatabaseForm(dto.DatabaseFormId);
        }

        bool needCommit = false;
        foreach (var item in dto.ImageLink)
        {
            var responseJsonObject = await CreateImageryAdditionAPI(item);

            if (responseJsonObject != null && responseJsonObject["image1"] != null)
            {
                var entityImage1 = _mapper.Map<DatabaseFormImages>(dto);
                entityImage1.ImageLink = "/" + Convert.ToString(responseJsonObject["image1"]);
                entityImage1.CreatedById = DeserializeToken.GetLoggedInUserId(header);
                entityImage1.ImageName = Path.GetFileName(entityImage1.ImageLink);
                entityImage1.DatabaseFormImagesType = DatabaseFormImagesType.ImageryAdditions;
                if (!await IsImageAlreadyExists(entityImage1.ImageLink, dto.DatabaseFormId))
                {
                    await _databaseFormImagesRepository.AddAsync(entityImage1);
                    needCommit = true;
                }

                var entityImage2 = _mapper.Map<DatabaseFormImages>(dto);
                entityImage2.ImageLink = "/" + Convert.ToString(responseJsonObject["image2"]);
                entityImage2.CreatedById = DeserializeToken.GetLoggedInUserId(header);
                entityImage2.ImageName = Path.GetFileName(entityImage2.ImageLink);
                entityImage2.DatabaseFormImagesType = DatabaseFormImagesType.ImageryAdditions;

                if (!await IsImageAlreadyExists(entityImage2.ImageLink, dto.DatabaseFormId))
                {
                    await _databaseFormImagesRepository.AddAsync(entityImage2);
                    needCommit = true;
                }

            }
        }

        if (needCommit)
        {
            await _unitOfWork.CommitAsync();
            await ProcessAnnotatedImage(dto.DatabaseFormId);
        }

        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Check if the image already exists in the database
    /// </summary>
    /// <param name="imageUrl"></param>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    private async Task<bool> IsImageAlreadyExists(string imageUrl, Guid databaseFormId)
    {
        int isImageExists = await _databaseFormImagesRepository.AsNoTracking().Where(m => m.DatabaseFormId == databaseFormId && m.DatabaseFormImagesType == DatabaseFormImagesType.ImageryAdditions && m.ImageLink == imageUrl).CountAsync();
        return isImageExists > 0;
    }

    /// <summary>
    /// Create Imagery Addition API
    /// </summary>
    /// <param name="imageUrl"></param>
    /// <returns></returns>
    private async Task<JObject> CreateImageryAdditionAPI(string imageUrl)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("ImageryAdditionHttpClient");
            var cutImageObj = new
            {
                url = _awsSettings.CloudfrontImageUrl + imageUrl,
                width = _removeBackgroundSettings.Width,
                height = _removeBackgroundSettings.Height,
                bucketName = _awsSettings.AwsBucketName,
                extension = Path.GetExtension(imageUrl).Replace(".", ""),
                maxsize = _removeBackgroundSettings.Maxsize
            };

            var cropObj = Newtonsoft.Json.JsonConvert.SerializeObject(cutImageObj);
            var requestContent = new StringContent(cropObj, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(_removeBackgroundSettings.ImageryAdditionEndpoint, requestContent);
            var responseJson = await response.Content.ReadAsStringAsync();
            var responseJsonObject = JsonConvert.DeserializeObject<JObject>(responseJson);
            return responseJsonObject;
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "CreateImageryAdditionAPI",
                RequestHeader = $"Image: {imageUrl}",
                RequestJson = "",
                ResponseJson = ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
            return null;
        }
    }

    /// <summary>
    /// Send Imagery Addition Request to Queue
    /// </summary>
    /// <param name="imageUrl"></param>
    /// <param name="databaseFormId"></param>
    /// <param name="createdBy"></param>
    /// <returns></returns>
    private async Task SentImageryAdditionRequestToQueue(string imageUrl, string databaseFormId, string createdBy)
    {
        try
        {
            JObject imaginaryAdditionRequest = new()
            {
                ["imageUrl"] = imageUrl,
                ["databaseFormId"] = databaseFormId,
                ["createdBy"] = createdBy
            };
            await _awsSqsHelper.SendMessageAsync(JsonConvert.SerializeObject(imaginaryAdditionRequest), _awsSettings, _awsSettings.ImaginaryGenerationSqsUrl);
        }
        catch (Exception ex)
        {
            ErrorLog obj = new ErrorLog()
            {
                Name = "SentImageryAdditionRequestToQueue - DatabaseFormId - " + databaseFormId,
                Description = ex.Message
            };
            _errorLogService.CreateBySP(obj);
        }
    }

    /// <summary>
    /// Get Category Option Name
    /// </summary>
    /// <param name="categoryOptionId"></param>
    /// <returns></returns>
    private async Task<string> GetCategoryOptionName(Guid categoryOptionId)
    {
        string categoryOptionText = (await _categoryOptionRepository.AsNoTracking().FirstAsync(s => s.Id == categoryOptionId))?.CategoryOptionName;
        if (categoryOptionText == "Armpit to armpit (inches)")
        {
            return "MeanArmpitToArmpit";
        }
        else if (categoryOptionText == "Length (inches)")
        {
            return "MeanLength";
        }
        else if (categoryOptionText == "Collar to hem (inches)")
        {
            return "MeanCollarToHem";
        }
        else if (categoryOptionText == "UK Shoe Size")
        {
            return "MeanUKShoeSize";
        }
        else if (categoryOptionText == "US Shoe Size")
        {
            return "MeanUsShoeSize";
        }
        else if (categoryOptionText == "Sole Length")
        {
            return "MeanSoleLength";
        }
        else if (categoryOptionText == "Height (inches)")
        {
            return "MeanHeight";
        }
        else if (categoryOptionText == "Width (inches)")
        {
            return "MeanWidth";
        }
        else if (categoryOptionText == "Chest Size ")
        {
            return "MeanChestSize";
        }
        else if (categoryOptionText == "Waist (inches)")
        {
            return "MeanWaist";
        }
        else if (categoryOptionText == "Armpit to cuff (inches)")
        {
            return "MeanArmpitToCuff";
        }
        else if (categoryOptionText == "EU Shoe Size")
        {
            return "MeanEUShoeSize";
        }
        else if (categoryOptionText == "Circumference (inches)")
        {
            return "MeanCircumference";
        }
        else if (categoryOptionText == "Heel Height (inches)")
        {
            return "MeanHeelHeight";
        }

        return "";
    }

    /// <summary>
    /// Get Database Form Image for Review
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public async Task<Result> GetDatabaseFormImageForReview(Guid databaseFormId)
    {

        var assignData = _databaseFormImagesRepository.AsNoTracking()
            .Include(i => i.DatabaseForm)
            .Where(w => w.DatabaseFormId == databaseFormId)
            .OrderBy(o => o.ImageName)
            .Select(s => new DatabaseFormAssignedImageListDto()
            {
                Id = s.Id,
                DatabaseFormId = s.DatabaseFormId,
                DatabaseFormImagesType = s.DatabaseFormImagesType,
                ImageLink = s.ImageLink,
                ImageName = s.ImageName,
                IsSKUReference = s.IsSKUReference,
                SourceImageName = s.SourceImageName,
                SourceImageLink = s.SourceImageLink
            }).ToList();

        var imaginaryAdditions = assignData.Where(m => m.DatabaseFormImagesType == DatabaseFormImagesType.ImageryAdditions);
        if (imaginaryAdditions.Count() > 0)
        {
            assignData = assignData.Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.ImageryAdditions).ToList();
            assignData.InsertRange(imaginaryAdditions.Count() == 1 ? 1 : 2, imaginaryAdditions);
        }

        //Pool Images
        DatabaseFormImageListDto obj = new DatabaseFormImageListDto();
        obj.AssignedImages = assignData;
        return await new Result().SetDataAsync(obj);
    }

    /// <summary>
    /// Get Assigned Database Form Image
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public async Task<Result> GetAssignedDatabaseImageAsnyc(Guid databaseFormId)
    {
        var assignData = _databaseFormImagesRepository.AsNoTracking()
            .Include(i => i.DatabaseForm)
            .Where(w => w.DatabaseFormId == databaseFormId)
            .OrderBy(o => o.ImageName)
            .Select(s => new DatabaseFormAssignedImageListDto()
            {
                Id = s.Id,
                DatabaseFormId = s.DatabaseFormId,
                DatabaseFormImagesType = s.DatabaseFormImagesType,
                ImageLink = s.ImageLink,
                ImageName = s.ImageName,
                IsSKUReference = s.IsSKUReference,
                SourceImageName = s.SourceImageName,
                SourceImageLink = s.SourceImageLink
            }).ToList();

        var enchanceimages = assignData.Where(m => m.DatabaseFormImagesType == DatabaseFormImagesType.EnhancedImage).ToList();
        if (enchanceimages.Count > 0)
        {
            assignData = assignData.Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.EnhancedImage).ToList();
            assignData.InsertRange(0, enchanceimages);
        }

        // Handle imagery additions first
        var imaginaryAdditions = assignData.Where(m => m.DatabaseFormImagesType == DatabaseFormImagesType.ImageryAdditions).ToList();
        if (imaginaryAdditions.Count > 0)
        {
            assignData = assignData.Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.ImageryAdditions).ToList();
            assignData.InsertRange(imaginaryAdditions.Count == 1 ? 1 : 2, imaginaryAdditions);
        }

        // Handle annotated images (type 4)
        var annotatedImages = assignData.Where(m => m.DatabaseFormImagesType == DatabaseFormImagesType.AnnonatedImages).ToList();
        if (annotatedImages.Count > 0)
        {
            assignData = assignData.Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.AnnonatedImages).ToList();
            // Insert annotated images in second-to-last position
            assignData.InsertRange(assignData.Count - 1, annotatedImages);
        }

        DatabaseFormImageListDto obj = new DatabaseFormImageListDto
        {
            AssignedImages = assignData
        };
        return await new Result().SetDataAsync(obj);
    }

    /// <summary>
    /// Get Database Form Image
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public async Task<Result> GetDatabaseFormImageAsync(Guid databaseFormId)
    {
        try
        {
            var folderName = GetFolderName(databaseFormId);

            var assignData = _databaseFormImagesRepository.AsNoTracking()
                .Include(i => i.DatabaseForm)
                .Where(w => w.DatabaseFormId == databaseFormId)
                .OrderBy(o => o.ImageName)
                .Select(s => new DatabaseFormAssignedImageListDto()
                {
                    Id = s.Id,
                    DatabaseFormId = s.DatabaseFormId,
                    DatabaseFormImagesType = s.DatabaseFormImagesType,
                    ImageLink = s.ImageLink,
                    ImageName = s.ImageName,
                    IsSKUReference = s.IsSKUReference,
                    SourceImageName = s.SourceImageName,
                    SourceImageLink = s.SourceImageLink
                }).ToList();

            // Handle imagery additions first
            var imaginaryAdditions = assignData.Where(m => m.DatabaseFormImagesType == DatabaseFormImagesType.ImageryAdditions).ToList();
            if (imaginaryAdditions.Count > 0)
            {
                assignData = assignData.Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.ImageryAdditions).ToList();
                assignData.InsertRange(imaginaryAdditions.Count == 1 ? 1 : 2, imaginaryAdditions);
            }

            // Handle annotated images (type 4)
            var annotatedImages = assignData.Where(m => m.DatabaseFormImagesType == DatabaseFormImagesType.AnnonatedImages).ToList();
            if (annotatedImages.Count > 0)
            {
                assignData = assignData.Where(m => m.DatabaseFormImagesType != DatabaseFormImagesType.AnnonatedImages).ToList();
                // Insert annotated images in second-to-last position
                assignData.InsertRange(assignData.Count - 1, annotatedImages);
            }

            var doNotUseImage = _databaseFormDoNotUseImagesRepository.AsNoTracking()
                .Where(w => w.FolderName == folderName).ToList();

            //Pool Images
            DatabaseFormImageListDto obj = new DatabaseFormImageListDto();
            obj.DoNotUseImages = new List<DatabaseFromPoolImagesDto>();
            obj.AssignedImages = assignData;
            string directoryName = "files/" + folderName;
            var poolImages = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();

            if (poolImages != null)
                poolImages.Sort();

            List<DatabaseFromPoolImagesDto> objPool = new List<DatabaseFromPoolImagesDto>();
            if (poolImages != null)
            {
                foreach (var item in poolImages)
                {
                    var name = item.Split("/");
                    if (name.Length > 1 && !(name[1].StartsWith("DONOTUSE") || name[1].StartsWith("Do_not_use")))
                    {
                        var isExist = assignData.Any(a => Path.GetFileNameWithoutExtension(a.ImageLink).Contains(Path.GetFileNameWithoutExtension(item)));
                        if (!isExist)
                        {
                            var isDoNoUseImage = doNotUseImage.Any(a => (Path.GetFileNameWithoutExtension(a.ImageLink).Contains(Path.GetFileNameWithoutExtension(item))));
                            var temp = new DatabaseFromPoolImagesDto()
                            {
                                Img = "/files/" + item,
                                IsSelected = false,
                                ImageName = System.IO.Path.GetFileName(item),
                                IsDoNotUse = false
                            };
                            if (!isDoNoUseImage)
                                objPool.Add(temp);
                        }
                    }
                }
            }

            string editedDirectoryName = "EditedFiles/" + folderName;

            var editedImages = _awsStore.GetFiles(editedDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).Where(m => !m.Contains("_Part_")).ToList();
            if (editedImages != null)
            {
                editedImages.Sort();
                editedImages = editedImages.OrderBy(x => x.Split('-').Last().Split('.')[0]).ToList();
            }

            List<DatabaseFromPoolImagesDto> objEdited = new List<DatabaseFromPoolImagesDto>();
            if (editedImages != null)
            {
                foreach (var item in editedImages)
                {
                    var name = item.Split("/");
                    if (name.Length > 1 && !(name[1].StartsWith("DONOTUSE") || name[1].StartsWith("Do_not_use")))
                    {
                        var isExist = assignData.Any(a => Path.GetFileNameWithoutExtension(a.ImageLink).Contains(Path.GetFileNameWithoutExtension(item)));
                        if (!isExist)
                        {
                            var isDoNoUseImage = doNotUseImage.Any(a => (Path.GetFileNameWithoutExtension(a.ImageLink).Contains(Path.GetFileNameWithoutExtension(item))));

                            var temp = new DatabaseFromPoolImagesDto()
                            {
                                Img = "/EditedFiles/" + item,
                                IsSelected = false,
                                ImageName = System.IO.Path.GetFileName(item),
                                IsDoNotUse = false
                            };
                            if (!isDoNoUseImage)
                                objEdited.Add(temp);
                            else
                                obj.DoNotUseImages.Add(temp);


                        }
                    }
                }
            }

            var usedImage = _databaseFormImagesRepository.AsNoTracking()
                .Where(w => w.ImageLink.Contains("/" + folderName + "/"))
                .GroupBy(p => p.ImageLink)
                .Select(g => new { name = g.Key, count = g.Count() }).ToList();


            List<DatabaseFromPoolImagesDto> mainPool = new List<DatabaseFromPoolImagesDto>();
            List<DatabaseFromPoolImagesDto> lastPool = new List<DatabaseFromPoolImagesDto>();
            foreach (DatabaseFromPoolImagesDto pool in objPool)
            {
                var fil = usedImage.Any(a => System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(a.name)) == System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(pool.Img)));
                if (fil)
                {
                    pool.IsLast = true;
                    lastPool.Add(pool);
                }
                else
                    mainPool.Add(pool);

            }

            foreach (DatabaseFromPoolImagesDto item in lastPool)
            {
                mainPool.Add(item);
            }

            foreach (var item in doNotUseImage)
            {

                var isExistInFTP = poolImages.Any(a => Path.GetFileNameWithoutExtension(a).Contains(System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(item.ImageLink))));
                if (isExistInFTP)
                {
                    var temp = new DatabaseFromPoolImagesDto()
                    {
                        Img = item.ImageLink,
                        IsSelected = false,
                        ImageName = System.IO.Path.GetFileName(item.ImageLink),
                        IsDoNotUse = true
                    };
                    mainPool.Add(temp);
                }
            }

            obj.PoolImages = mainPool;

            List<DatabaseFromPoolImagesDto> mainEdited = new List<DatabaseFromPoolImagesDto>();
            List<DatabaseFromPoolImagesDto> lastEdited = new List<DatabaseFromPoolImagesDto>();
            foreach (DatabaseFromPoolImagesDto edited in objEdited)
            {
                var fil = usedImage.Any(a => System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(a.name)) == System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(edited.Img)));
                if (fil)
                {
                    edited.IsLast = true;
                    lastEdited.Add(edited);
                }
                else
                    mainEdited.Add(edited);

            }

            foreach (DatabaseFromPoolImagesDto item in lastEdited)
            {
                mainEdited.Add(item);
            }

            foreach (var item in doNotUseImage)
            {
                var isExistInFTP = editedImages.Any(a => Path.GetFileNameWithoutExtension(a).Contains(System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(item.ImageLink))));
                if (isExistInFTP)
                {
                    var temp = new DatabaseFromPoolImagesDto()
                    {
                        Img = item.ImageLink,
                        IsSelected = false,
                        ImageName = System.IO.Path.GetFileName(item.ImageLink),
                        IsDoNotUse = true
                    };
                    mainEdited.Add(temp);
                }
                else
                {
                    var temp = new DatabaseFromPoolImagesDto()
                    {
                        Img = item.ImageLink,
                        IsSelected = false,
                        ImageName = System.IO.Path.GetFileName(item.ImageLink),
                        IsDoNotUse = true
                    };
                    mainEdited.Add(temp);
                    obj.DoNotUseImages.Add(temp);
                }
            }

            obj.EditedImages = new List<DatabaseFromPoolImagesDto>();

            foreach (var editItem in mainEdited)
            {
                var fileName = System.IO.Path.GetFileName(Path.GetFileNameWithoutExtension(editItem.Img).Split("-").Last().Split(".")[0]);
                if (4 >= fileName.Length)
                    obj.EditedImages.Add(editItem);
                else
                    obj.DoNotUseImages.Add(editItem);

            }
            return await new Result().SetDataAsync(obj);

        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Delete images
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    public async Task<Result> DeleteImagesAsync(IdsDto dto, string from)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _databaseFormDeleteValidator.ValidateResultAsync(dto?.Ids);
        if (!result.Success) return result;

        if (from?.ToUpper() == "REVIEW")
        {
            var databaseFormImage = await _databaseFormImagesRepository.GetByIdAsync(dto.Ids[0]);
            await UpdateImageReviewDatabaseForm(databaseFormImage.DatabaseFormId);
        }
        await DeleteImages(dto);

        return await new Result().SetSuccessAsync(Messages.RecordDelete, dto.Ids.Count);
    }

    /// <summary>
    /// Update the image review database form
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    private async Task UpdateImageReviewDatabaseForm(Guid databaseFormId)
    {
        var databaseForm = await _databaseFormRepository.GetByIdAsync(databaseFormId);
        if (!databaseForm.ImageReviewError)
        {
            databaseForm.ImageReviewError = true;
            await _databaseFormRepository.UpdateAsync(databaseForm);
            await _unitOfWork.CommitAsync();
        }
    }

    /// <summary>
    /// Delete images
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    private async Task DeleteImages(IdsDto dto)
    {
        foreach (var id in dto.Ids)
        {
            await _databaseFormImagesRepository.DeleteAsync(id);
        }
        await _unitOfWork.CommitAsync();

        ClearCache();
    }

    /// <summary>
    /// Delete all images by database studio id
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAllImagesByDatabaseStudioIdAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);

        var result = await _databaseFormDeleteValidator.ValidateResultAsync(dto?.Ids);
        if (!result.Success) return result;
        var id = dto.Ids[0];
        var imageIds = await _databaseFormImagesRepository.AsNoTracking()
            .Where(w => w.DatabaseFormId == id).Select(x => x.Id).ToListAsync();

        DatabaseForm databaseFormResult = _databaseFormRepository.AsNoTracking().Where(w => w.Id == id).FirstOrDefault();
        if (databaseFormResult != null)
        {
            databaseFormResult.IsAutoAssignedImages = false;
            await _databaseFormRepository.UpdateAsync(databaseFormResult);
            await _unitOfWork.CommitAsync();
        }

        if (imageIds.Count > 0)
            await DeleteImages(new IdsDto() { Ids = imageIds });
        else
            return await new Result().SetErrorAsync("Images not found.");

        return await new Result().SetSuccessAsync(Messages.RecordDelete, dto.Ids.Count);
    }

    /// <summary>
    /// Delete all images by studio id
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAllImagesByStudioIdAsync(DatabaseFormFilterDto dto, IHeaderDictionary header)
    {
        if (dto.StudioId == Guid.Empty || dto.UserId == Guid.Empty)
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);

        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var mappedUsers = await _adminUserService.GetMappedUsersAsync(loggedInUserId);

        var query = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.DatabaseFormImages)
            .Include(i => i.StudioForm.Studio)
            .Where(w => (isAdministrator || mappedUsers.Contains(w.CreatedById)) && !w.IsDelete)
            .AsQueryable();

        query = new DatabaseFormFilter(query, dto).FilteredQuery();
        var databaseForms = query.ToList();
        IdsDto dtoIds = new IdsDto();
        Guid databaseFormId = Guid.NewGuid();
        foreach (var databaseform in databaseForms)
        {
            databaseFormId = databaseform.Id;
            await RemoveImageryAdditionsImagesById(databaseform.Id);
            var ids = databaseform.DatabaseFormImages.Select(x => x.Id).ToList();
            if (ids.Count() > 0)
                dtoIds.Ids.AddRange(ids);

            if (databaseform.IsAutoAssignedImages)
            {
                DatabaseForm databaseFormResult = _databaseFormRepository.AsNoTracking().Where(w => w.Id == databaseform.Id).FirstOrDefault();
                if (databaseFormResult != null)
                {
                    databaseFormResult.IsAutoAssignedImages = false;
                    await _databaseFormRepository.UpdateAsync(databaseFormResult);
                }
            }
        }

        if (dtoIds.Ids.Count() > 0)
        {
            await DeleteImages(dtoIds);
            string folderName = GetFolderName(databaseFormId);
            string directoryName = "EditedFiles/" + folderName;
            var imaginaryAddition = _awsStore.GetFiles(directoryName, _awsSettings)
            .Select(s => s.Key)
            .Where(m => m.Contains("_Part_"))
            .ToList();
            foreach (var imageFile in imaginaryAddition)
            {
                await _awsStore.DeleteImage(imageFile, _awsSettings);
            }
        }
        else
            return await new Result().SetErrorAsync("Images not found.");
        return await new Result().SetSuccessAsync(Messages.RecordDelete, dtoIds.Ids.Count);

    }

    /// <summary>
    /// Clear the cache
    /// </summary>
    private static void ClearCache()
    {
        DatabaseFormCacheManager.ClearCache();
    }

    /// <summary>
    /// Fetch data from studio
    /// </summary>
    /// <param name="header"></param>
    /// <returns></returns>
    public Result FetchDataFromStudio(IHeaderDictionary header)
    {
        try
        {

            if (!FetchDataFromStudioDto.IsProcessing)
            {
                FetchDataFromStudioDto.IsProcessing = true;

                var loggedInUserId = header == null ? _adminUserService.GetRishviAdminUserId() : DeserializeToken.GetLoggedInUserId(header);

                bool isAdministrator = _adminUserService.Check_LoggedInUserIsAdministratorOrNot(loggedInUserId);
                DataSet ds = new DataSet();
                using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
                {


                    SqlCommand cmd1 = new SqlCommand("SP_FetchDataFromStudio", conn);
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.Parameters.AddWithValue("@loggedInUserId", loggedInUserId);
                    cmd1.Parameters.AddWithValue("@isAdministrator", isAdministrator);
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd1;
                    da.Fill(ds);

                    conn.Close();

                }
                FetchDataFromStudioDto.IsProcessing = false;
                return new Result().SetSuccess("Studio Form data fetched successfully.");

            }
            else
            {
                return new Result().SetError("Studio Form data fetched is already processing");
            }

        }
        catch (Exception ex)
        {
            FetchDataFromStudioDto.IsProcessing = false;
            return new Result().SetError(ex.Message.ToString());

        }
    }

    /// <summary>
    /// Assign all database form images
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task<Result> AssignAllDatabaseFormImages(PerformContext performContext)
    {
        DateTime endDate = DateTime.UtcNow;
        DateTime startDate = DateTime.UtcNow.AddDays(-7);
        var query = _databaseFormRepository.AsNoTracking()
            .Where(w => !w.IsDelete && w.CreatedAt.Date >= startDate.Date && w.CreatedAt.Date <= endDate.Date && !w.IsAutoAssignedImages && !w.IsDelete && !w.IsReview && !w.IsArchive).ToList();
        performContext.WriteLine("Total Records :" + Convert.ToString(query.Count));
        var generateImaginaryImageOnAutoAssign = this._generalSettingsRepository.Get(m => m.Key == "GENERATE_IMAGINARY_IMAGE_ON_AUTO_ASSIGN").ToList();
        bool shouldGenerateImaginaryImage = generateImaginaryImageOnAutoAssign?.Count() > 0 == true && generateImaginaryImageOnAutoAssign.FirstOrDefault().Value?.ToUpper() == "YES";

        foreach (var id in query)
        {
            string returnMsg = await assignedImagesByDatabaseFormIdAsync(id.Id, null);
            if (string.IsNullOrEmpty(returnMsg))
            {
                await SendImagesToAIstetic(id.Id, performContext);

                if (shouldGenerateImaginaryImage)
                {
                    BackgroundJob.Enqueue(() => this.GenerateImaginaryImagesFromDatabaseForm(new List<DatabaseForm>() { id }));
                }
            }
        }

        return await new Result().SetSuccessAsync("Images are assigned successfully.");
    }

    /// <summary>
    /// Update AIstetic data
    /// </summary>
    /// <param name="databaseFormIds"></param>
    /// <returns></returns>
    public async Task<Result> UpdateAIstetic(List<string> databaseFormIds)
    {
        List<AisteticData> data = await _aisteticDataRepository
            .AsNoTracking()
            .Where(m => databaseFormIds.Contains(m.DatabaseFormId.ToString()))
            .ToListAsync();

        return await CallAiApi(data);
    }

    /// <summary>
    /// Call AI API to get the data
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public async Task<Result> CallAiApi(List<AisteticData> data)
    {
        bool isDataUpdateRequired = false;
        var userInternalTaggingApi = _generalSettingsRepository.Get(m => m.Key == "USE-INTERNAL-TAGGING-API").FirstOrDefault()?.Value?.ToUpper() == "TRUE";
        foreach (var item in data)
        {
            try
            {
                var response = await _aisteticService.Get(item.AisteticId, userInternalTaggingApi);
                item.ProcessedResponse = response.Item2;
                isDataUpdateRequired = true;
                var getResponse = response.Item1;
                item.IsSuccess = getResponse?.Status ?? item.IsSuccess;
                item.Message = getResponse?.Message;
                if (getResponse?.Status == true)
                {
                    item.Accents = getResponse.Data?.Tag?.Accents?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.Accents)
                        : "";
                    item.AccentsConfidence = getResponse.Data?.Tag?.AccentsConfidence;

                    item.AnnotatedImg = getResponse.Data?.AnnotatedImg;

                    item.Brand = getResponse.Data?.Tag?.Brand;
                    item.BrandConfidence = getResponse.Data?.Tag?.BrandConfidence;

                    item.Category = getResponse.Data?.Tag?.Category;
                    item.CategoryConfidence = getResponse.Data?.Tag?.CategoryConfidence;

                    item.Closure = getResponse.Data?.Tag?.Closure;
                    item.ClosureConfidence = getResponse.Data?.Tag?.ClosureConfidence;
                    item.ClosureAlternatives = getResponse.Data?.Tag?.ClosureAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.ClosureAlternatives)
                        : "";

                    item.Colour = getResponse.Data?.Tag?.Colour;
                    item.ColourConfidence = getResponse.Data?.Tag?.ColourConfidence;
                    item.ColourAlternatives = getResponse.Data?.Tag?.ColourAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.ColourAlternatives)
                        : "";

                    item.EbayCategory = getResponse.Data?.Tag?.EbayCategory;
                    item.EbayCategoryConfidence = getResponse.Data?.Tag?.EbayCategoryConfidence;

                    item.FabricType = getResponse.Data?.Tag?.FabricType;
                    item.FabricTypeConfidence = getResponse.Data?.Tag?.FabricTypeConfidence;
                    item.FabricTypeAlternatives = getResponse.Data?.Tag?.FabricTypeAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.FabricTypeAlternatives)
                        : "";

                    item.Features = getResponse.Data?.Tag?.Features?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.Features)
                        : "";
                    item.FeaturesConfidence = getResponse.Data?.Tag?.FeaturesConfidence;

                    item.Fit = getResponse.Data?.Tag?.Fit;
                    item.FitConfidence = getResponse.Data?.Tag?.FitConfidence;
                    item.FitAlternatives = getResponse.Data?.Tag?.FitAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.FitAlternatives)
                        : "";

                    item.Gender = getResponse.Data?.Tag?.Gender;
                    item.GenderConfidence = getResponse.Data?.Tag?.GenderConfidence;

                    item.ItemType = getResponse.Data?.Tag?.ItemType;
                    item.ItemTypeConfidence = getResponse.Data?.Tag?.ItemTypeConfidence;
                    item.ItemTypeAlternatives = getResponse.Data?.Tag?.ItemTypeAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.ItemTypeAlternatives)
                        : "";

                    item.Material = getResponse.Data?.Tag?.Material;
                    item.MaterialConfidence = getResponse.Data?.Tag?.MaterialConfidence;

                    item.Model = getResponse.Data?.Tag?.Model;
                    item.ModelConfidence = getResponse.Data?.Tag?.ModelConfidence;

                    item.Neckline = getResponse.Data?.Tag?.Neckline;
                    item.NecklineConfidence = getResponse.Data?.Tag?.NecklineConfidence;

                    item.Pattern = getResponse.Data?.Tag?.Pattern;
                    item.PatternConfidence = getResponse.Data?.Tag?.PatternConfidence;

                    item.SleeveLength = getResponse.Data?.Tag?.SleeveLength;
                    item.SleeveLengthConfidence = getResponse.Data?.Tag?.SleeveLengthConfidence;

                    item.ShoeShaftStyle = getResponse.Data?.Tag?.ShoeShaftStyle;
                    item.ShoeShaftStyleConfidence = getResponse.Data?.Tag?.ShoeShaftStyleConfidence;

                    item.ToeShape = getResponse.Data?.Tag?.ToeShape;
                    item.ToeShapeConfidence = getResponse.Data?.Tag?.ToeShapeConfidence;

                    item.Style = getResponse.Data?.Tag?.Style;
                    item.StyleConfidence = getResponse.Data?.Tag?.StyleConfidence;

                    item.Measurements = getResponse.Data?.Measurements != null ? JsonConvert.SerializeObject(getResponse.Data?.Measurements) : "";

                    item.Description = StringHelper.CleanAiSteticString(getResponse.Data?.Tag?.Description);
                    item.WashingInstructions = StringHelper.CleanAiSteticString(getResponse.Data?.Tag?.WashingInstructions);
                    item.ExactMaterialComposition = StringHelper.CleanAiSteticString(getResponse.Data?.Tag?.ExactMaterialComposition);
                    item.CountryOfManufacture = StringHelper.CleanAiSteticString(getResponse.Data?.Tag?.CountryOfManufacture);
                    item.Condition = StringHelper.CleanAiSteticString(getResponse.Data?.Tag?.Condition);

                    item.FabricFitType = getResponse.Data?.Tag?.FabricFitType;
                    item.FabricFitAlternatives = getResponse.Data?.Tag?.FabricFitAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.FabricFitAlternatives)
                        : "";
                    item.FabricFitConfidence = getResponse.Data?.Tag?.FabricFitConfidence;

                    item.Accent = getResponse.Data?.Tag?.Accent;

                    item.Defects = getResponse.Data?.Tag?.Defects != null ? JsonConvert.SerializeObject(getResponse.Data?.Tag?.Defects) : "";

                    item.FeatureType = getResponse.Data?.Tag?.FeatureType;
                    item.FeatureTypeAlternatives = getResponse.Data?.Tag?.FeatureTypeAlternatives?.Count > 0
                        ? string.Join(",", getResponse.Data?.Tag?.FeatureTypeAlternatives)
                        : "";
                    item.FeatureTypeConfidence = getResponse.Data?.Tag?.FeatureTypeConfidence;

                    item.LabelSize = getResponse.Data?.Tag?.LabelSize;

                    item.ListingTitle = getResponse.Data?.Tag?.ListingTitle;

                    item.RecommendPrice = getResponse.Data?.Tag?.RecommendPrice;

                    item.Complete = getResponse.Data?.Status?.ToUpper() == "COMPLETE";
                    item.RetryCount = item.Complete ? item.RetryCount : (item.RetryCount + 1);

                    await UpdateDatabaseFormAiData(item);
                }
                else
                {
                    item.RetryCount = (item.RetryCount + 1);
                }
            }
            catch (Exception ex)
            {
                item.IsSuccess = false;
                item.Message = ex.Message;
                item.RetryCount = (item.RetryCount + 1);
            }
            await _aisteticDataRepository.UpdateAsync(item);
        }

        if (isDataUpdateRequired)
        {
            await _unitOfWork.CommitAsync();
        }

        return await new Result().SetSuccessAsync("Record Updated successfully.");
    }

    /// <summary>
    /// Update all AI data.
    /// </summary>
    /// <returns></returns>
    public async Task UpdateAllAiData()
    {
        var aidata = _aisteticDataRepository.Get().Where(m => m.Complete == false).ToList();
        foreach (var item in aidata)
        {
            await UpdateDatabaseFormAiData(item);
        }
    }

    /// <summary>
    /// Update the database form with AI data.
    /// </summary>
    /// <param name="aistetic"></param>
    /// <returns></returns>
    public async Task UpdateDatabaseFormAiData(AisteticData aistetic)
    {
        if (aistetic != null)
        {
            DatabaseForm databaseForm = await _databaseFormRepository.GetByIdAsync(aistetic.DatabaseFormId);
            if (databaseForm == null)
            {
                return;
            }

            bool datachanged = false;

            if ((!string.IsNullOrEmpty(aistetic.Brand) && databaseForm.BrandId == null) || databaseForm.IsBrandIdAIData)
            {
                LookUp brand = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Brand && m.LookUpMasterId == 1);
                if (brand != null)
                {
                    databaseForm.BrandId = brand.Id;
                    databaseForm.IsBrandIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Gender) && databaseForm.GenderId == null) || databaseForm.IsGenderIdAIData)
            {
                LookUp gender = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Gender && m.LookUpMasterId == 22);
                if (gender != null)
                {
                    databaseForm.GenderId = gender.Id;
                    databaseForm.IsGenderIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Category) && databaseForm.CategoryId == null) || databaseForm.IsCategoryIdAIData)
            {
                LookUp category = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Category && m.LookUpMasterId == 2);
                if (category != null)
                {
                    databaseForm.CategoryId = category.Id;
                    databaseForm.IsCategoryIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.EbayCategory) && databaseForm.EbayCategoryId == null) || databaseForm.IsEbayCategoryIdAIData)
            {
                var ebaycategory = await _ebayCategoryRepository.AsNoTracking().FirstOrDefaultAsync(m => m.EbayCategoryName == aistetic.EbayCategory && m.CategoryId == databaseForm.CategoryId && m.GenderId == databaseForm.GenderId);
                if (ebaycategory != null)
                {
                    databaseForm.EbayCategoryId = ebaycategory.Id;
                    databaseForm.IsEbayCategoryIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.ItemType) && databaseForm.ItemTypeId == null) || databaseForm.IsItemTypeIdAIData)
            {
                var itemType = await _itemTypeRepository.AsNoTracking().FirstOrDefaultAsync(m => m.ItemName == aistetic.ItemType && m.EbayCategoryId == databaseForm.EbayCategoryId && m.CategoryId == databaseForm.CategoryId);
                if (itemType != null)
                {
                    databaseForm.ItemTypeId = itemType.Id;
                    databaseForm.IsItemTypeIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.FabricFitType) && databaseForm.FabricsFitsTypeId == null) ||
                databaseForm.IsFabricsFitsTypeIdAIData)
            {
                var fabricFitType = await _fabricsFitTypeRepository.AsNoTracking().FirstOrDefaultAsync(m => m.FabricsFitsName == aistetic.FabricFitType && m.EbayCategoryId == databaseForm.EbayCategoryId && m.CategoryId == databaseForm.CategoryId);
                if (fabricFitType != null)
                {
                    databaseForm.FabricsFitsTypeId = fabricFitType.Id;
                    databaseForm.IsFabricsFitsTypeIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.FeatureType) && databaseForm.FeaturesTypeId == null) ||
                databaseForm.IsFeaturesTypeIdAIData)
            {
                var featureType = await _featuresTypeRepository.AsNoTracking().FirstOrDefaultAsync(m => m.FeatureName == aistetic.FeatureType && m.EbayCategoryId == databaseForm.EbayCategoryId && m.CategoryId == databaseForm.CategoryId);
                if (featureType != null)
                {
                    databaseForm.FeaturesTypeId = featureType.Id;
                    databaseForm.IsFeaturesTypeIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Colour) && databaseForm.ColourId == null) || databaseForm.IsColourIdAIData)
            {
                LookUp color = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Colour && m.LookUpMasterId == 7);
                if (color != null)
                {
                    databaseForm.ColourId = color.Id;
                    databaseForm.IsColourIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Pattern) && databaseForm.PatternId == null) || databaseForm.IsPatternIdAIData)
            {
                LookUp pattern = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Pattern && m.LookUpMasterId == 11);
                if (pattern != null)
                {
                    databaseForm.PatternId = pattern.Id;
                    databaseForm.IsPatternIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Material) && databaseForm.MaterialId == null) || databaseForm.IsMaterialIdAIData)
            {
                LookUp material = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Material && m.LookUpMasterId == 5);
                if (material != null)
                {
                    databaseForm.MaterialId = material.Id;
                    databaseForm.IsMaterialIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Model) && databaseForm.ModelId == null) || databaseForm.IsModelIdAIData)
            {
                LookUp model = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Model && m.LookUpMasterId == 10);
                if (model != null)
                {
                    databaseForm.ModelId = model.Id;
                    databaseForm.IsModelIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Style) && databaseForm.StyleId == null) || databaseForm.IsStyleIdAIData)
            {
                LookUp style = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Style && m.LookUpMasterId == 9);
                if (style != null)
                {
                    databaseForm.StyleId = style.Id;
                    databaseForm.IsStyleIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.FabricType) && databaseForm.FabricTypeId == null) || databaseForm.IsFabricTypeIdAIData)
            {
                LookUp fabricType = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.FabricType && m.LookUpMasterId == 13);
                if (fabricType != null)
                {
                    databaseForm.FabricTypeId = fabricType.Id;
                    databaseForm.IsFabricTypeIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Fit) && databaseForm.FitId == null) || databaseForm.IsFitIdAIData)
            {
                LookUp fit = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Fit && m.LookUpMasterId == 8);
                if (fit != null)
                {
                    databaseForm.FitId = fit.Id;
                    databaseForm.IsFitIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Closure) && databaseForm.ClouserId == null) || databaseForm.IsClourserIdAIData)
            {
                LookUp clousre = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Closure && m.LookUpMasterId == 12);
                if (clousre != null)
                {
                    databaseForm.ClouserId = clousre.Id;
                    databaseForm.IsClourserIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Neckline) && databaseForm.NecklineId == null) || databaseForm.IsNecklineIdAIData)
            {
                LookUp neckline = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.Neckline && m.LookUpMasterId == 14);
                if (neckline != null)
                {
                    databaseForm.NecklineId = neckline.Id;
                    databaseForm.IsNecklineIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.SleeveLength) && databaseForm.SleeveLengthId == null) || databaseForm.IsSleeveLengthIdAIData)
            {
                LookUp sleeveLength = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.SleeveLength && m.LookUpMasterId == 15);
                if (sleeveLength != null)
                {
                    databaseForm.SleeveLengthId = sleeveLength.Id;
                    databaseForm.IsSleeveLengthIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.ShoeShaftStyle) && databaseForm.ShoeShaftStyleId == null) || databaseForm.IsShoeShaftStyleIdAIData)
            {
                LookUp shoeShaftStyle = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.ShoeShaftStyle && m.LookUpMasterId == 16);
                if (shoeShaftStyle != null)
                {
                    databaseForm.ShoeShaftStyleId = shoeShaftStyle.Id;
                    databaseForm.IsShoeShaftStyleIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.ToeShape) && databaseForm.ToeShapeId == null) || databaseForm.IsToeShapeIdAIData)
            {
                LookUp toeShape = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(m => m.BrandName == aistetic.ToeShape && m.LookUpMasterId == 18);
                if (toeShape != null)
                {
                    databaseForm.ToeShapeId = toeShape.Id;
                    databaseForm.IsToeShapeIdAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.LabelSize) && (databaseForm.DescriptionLabelIds == null && databaseForm.DescriptionLabel == null)) || databaseForm.IsDescriptionLabelIdsAIData)
            {
                var descriptionLabel = await _descriptionLabelRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DescriptionLabelName == aistetic.LabelSize);

                if (descriptionLabel != null)
                {
                    databaseForm.DescriptionLabelIds = descriptionLabel.Id.ToString();
                }
                else
                {
                    databaseForm.DescriptionLabel = aistetic.LabelSize;
                }
                databaseForm.IsDescriptionLabelIdsAIData = true;
                datachanged = true;
            }

            if ((!string.IsNullOrEmpty(aistetic.Accents) && databaseForm.AccentsIds == null) ||
                databaseForm.IsAccentsIdsAIData)
            {
                var accentsList = aistetic.Accents
                    ?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(a => a.Trim())
                    .ToList() ?? new List<string>();

                if (accentsList.Count > 0)
                {
                    var lookups = await _lookUpRepository
                        .AsNoTracking()
                        .Where(m => m.LookUpMasterId == 4 && accentsList.Contains(m.BrandName))
                        .Select(x => x.Id)
                        .ToListAsync();

                    var lookupsIdsString = string.Join(",", lookups);

                    databaseForm.AccentsIds = lookupsIdsString;
                    databaseForm.IsAccentsIdsAIData = true;
                    datachanged = true;
                }
            }

            if ((!string.IsNullOrEmpty(aistetic.Features) && databaseForm.FeaturesIds == null) ||
                databaseForm.IsFeaturesIdsAIData)
            {
                var featuresList = aistetic.Features
                    ?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(a => a.Trim())
                    .ToList() ?? new List<string>();

                if (featuresList.Count > 0)
                {
                    var lookups = await _lookUpRepository
                        .AsNoTracking()
                        .Where(m => m.LookUpMasterId == 3 && featuresList.Contains(m.BrandName))
                        .Select(x => x.Id)
                        .ToListAsync();

                    var lookupsIdsString = string.Join(",", lookups);

                    databaseForm.FeaturesIds = lookupsIdsString;
                    databaseForm.IsFeaturesIdsAIData = true;
                    datachanged = true;
                }
            }

            if (!string.IsNullOrEmpty(aistetic.Description))
            {
                databaseForm.AiDescription = aistetic.Description;
                datachanged = true;
            }

            if (!string.IsNullOrEmpty(aistetic.WashingInstructions))
            {
                databaseForm.AiWashingInstructions = aistetic.WashingInstructions;
                datachanged = true;
            }

            if (!string.IsNullOrEmpty(aistetic.CountryOfManufacture))
            {
                databaseForm.AiCountryOfManufacture = aistetic.CountryOfManufacture;
                datachanged = true;
            }

            if (!string.IsNullOrEmpty(aistetic.ExactMaterialComposition))
            {
                databaseForm.AiExactMaterialComposition = aistetic.ExactMaterialComposition;
                datachanged = true;
            }

            if (!string.IsNullOrEmpty(aistetic.Condition))
            {
                databaseForm.AiCondition = aistetic.Condition;
                datachanged = true;
            }

            if (!string.IsNullOrEmpty(aistetic.Defects))
            {
                databaseForm.AiDefects = aistetic.Defects;
                datachanged = true;
            }

            if (datachanged)
            {
                await _databaseFormRepository.UpdateAsync(databaseForm);
                await _unitOfWork.CommitAsync();
            }

            var categoryOptions = _databaseFormCategoryOptionDetailRepository.AsNoTracking()
                .Include(i => i.CategoryOption).Where(w => w.DatabaseFormId == databaseForm.Id).ToList();

            bool categoryDataChanged = false;
            if (categoryOptions.Count > 0 && !string.IsNullOrEmpty(aistetic.Measurements))
            {
                JObject measurement = JObject.Parse(aistetic.Measurements);
                if (measurement != null)
                {
                    foreach (var item in categoryOptions)
                    {
                        if (string.IsNullOrEmpty(item.CategoryOptionValue) && measurement[item.CategoryOption.CategoryOptionName] != null)
                        {
                            item.CategoryOptionValue = Convert.ToString(measurement[item.CategoryOption.CategoryOptionName]);
                            item.IsAIData = true;
                            await _databaseFormCategoryOptionDetailRepository.UpdateAsync(item);
                            categoryDataChanged = true;
                        }
                    }
                }

                if (categoryDataChanged)
                {
                    await _unitOfWork.CommitAsync();
                }
            }
        }
    }

    /// <summary>
    /// Update AIstetic
    /// </summary>
    /// <returns></returns>
    public async Task<Result> UpdateAIstetic()
    {
        List<AisteticData> data = await _aisteticDataRepository
            .AsNoTracking()
            .Where(m => string.IsNullOrEmpty(m.AnnotatedImg) && m.RetryCount < 100 && !string.IsNullOrEmpty(m.AisteticId))
            .OrderBy(m => m.CreatedAt)
            .Take(75)
            .ToListAsync();

        return await CallAiApi(data);
    }

    /// <summary>
    /// Send Images To AIstetic
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <param name="context"></param>
    /// <param name="consolerglobalconfig"></param>
    /// <param name="priortyQueue"></param>
    /// <returns></returns>
    public async Task<Result> SendImagesToAIstetic(Guid databaseFormId, PerformContext context, bool consolerglobalconfig = true, bool priortyQueue = false)
    {
        var enableAIstetic = _generalSettingsRepository.Get(m => m.Key == "ENABLE-AISTETIC").ToList();
        var userInternalTaggingApi = _generalSettingsRepository.Get(m => m.Key == "USE-INTERNAL-TAGGING-API").FirstOrDefault()?.Value?.ToUpper() == "TRUE";
        if ((enableAIstetic.Count == 0 || enableAIstetic.FirstOrDefault()?.Value?.ToUpper() != "TRUE") && consolerglobalconfig)
        {
            return await new Result().SetSuccessAsync("Images sent successfully to AIstetic.");
        }

        AisteticData aisteticData = new AisteticData
        {
            CreatedAt = DateTime.UtcNow,
            DatabaseFormId = databaseFormId
        };

        bool shouldSavePrimary = false;
        bool imageAlreadySent = _aisteticDataRepository.AsNoTracking().Any(m => m.DatabaseFormId == databaseFormId);
        if (!imageAlreadySent)
        {
            List<DatabaseFormImages> assignedImages = await _databaseFormImagesRepository.AsNoTracking().Where(m => m.DatabaseFormId == databaseFormId).OrderBy(o => o.ImageName).ToListAsync();

            try
            {
                context?.WriteLine("DatabaseFormId:" + databaseFormId.ToString());
                if (assignedImages?.Count > 0)
                {
                    context?.WriteLine("Total image:" + assignedImages?.Count);
                    DatabaseForm databaseForm = await _databaseFormRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == databaseFormId);
                    StudioForm studioForm = await _studioFormRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == databaseForm.StudioFormId);
                    LookUp brand = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == databaseForm.BrandId);
                    LookUp gender = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == databaseForm.GenderId);
                    LookUp studio = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == studioForm.StudioId);
                    LookUp category = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == databaseForm.CategoryId);
                    LookUp material = await _lookupRepository.AsNoTracking().FirstOrDefaultAsync(m => m.Id == databaseForm.MaterialId);

                    (string request, string response) = await UploadImageDetails(aisteticData, brand, gender, studio, assignedImages, category, material, userInternalTaggingApi, context);
                    if (priortyQueue)
                    {
                        await _aisteticService.PriorityQueue(assignedImages.FirstOrDefault().Id.ToString(), userInternalTaggingApi);
                    }
                    aisteticData.Request = request;
                    aisteticData.Response = response;
                    aisteticData.PriortyQueue = priortyQueue.ToString();
                    if (string.IsNullOrEmpty(aisteticData.AisteticId))
                    {
                        return await new Result().SetSuccessAsync("Image object didn't build.");
                    }

                    shouldSavePrimary = true;
                }
            }
            catch (Exception ex)
            {
                aisteticData.IsSuccess = false;
                aisteticData.Message = ex.Message;
            }

            await _aisteticDataRepository.AddAsync(aisteticData);
            if (shouldSavePrimary)
            {
                await _unitOfWork.CommitAsync();
            }

            if (priortyQueue)
            {
                List<string> databaseids = new List<string>() { databaseFormId.ToString() };
                await UpdateAIstetic(databaseids);
            }
        }

        var result = new Result();
        await result.SetSuccessAsync("Images sent successfully to AIstetic.");
        result.SetData(shouldSavePrimary);
        return result;
    }

    /// <summary>
    /// Upload Image Details
    /// </summary>
    /// <param name="aisteticData"></param>
    /// <param name="brand"></param>
    /// <param name="gender"></param>
    /// <param name="studio"></param>
    /// <param name="assignedImages"></param>
    /// <param name="category"></param>
    /// <param name="material"></param>
    /// <param name="userInternalTaggingApi"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    private async Task<(string, string)> UploadImageDetails(AisteticData aisteticData, LookUp brand, LookUp gender, LookUp studio, List<DatabaseFormImages> assignedImages, LookUp category, LookUp material, bool userInternalTaggingApi, PerformContext context)
    {
        string id = $"{assignedImages.FirstOrDefault().Id}";
        aisteticData.AisteticId = id;

        var request = new AIsteticUploadRequest()
        {
            Uuid = id,
            ImageUrl = GetImagesForAI(assignedImages),
            Attribute = new AttributeDetails()
            {
                Brand = brand?.BrandName ?? string.Empty,
                Gender = gender?.BrandName ?? string.Empty,
                Studio = studio?.BrandName.Replace("Studio ", string.Empty),
                Category = category?.BrandName ?? string.Empty,
                Material = material?.BrandName ?? string.Empty,
            }
        };
        if (request.ImageUrl.Count == 0)
        {
            context?.WriteLine("No images found for AIstetic upload.");
            return (string.Empty, string.Empty);
        }

        context?.WriteLine("Request:" + JsonConvert.SerializeObject(request));

        var result = await _aisteticService.UploadImage(request, userInternalTaggingApi);
        if (result.Item1 != null)
        {
            aisteticData.IsSuccess = result.Item1.Status;
            aisteticData.Message = result.Item1.Message;
        }

        context?.WriteLine("Response:" + JsonConvert.SerializeObject(aisteticData));
        return (JsonConvert.SerializeObject(request), JsonConvert.SerializeObject(result.Item2));
    }

    /// <summary>
    /// Get Images For AI
    /// </summary>
    /// <param name="assignedImages"></param>
    /// <returns></returns>
    private List<string> GetImagesForAI(List<DatabaseFormImages> assignedImages)
    {
        assignedImages = assignedImages.Where(m => !m.IsSKUReference).ToList();

        string directoryName = assignedImages[0].ImageLink.Replace("/EditedFiles", "/files").Replace(Path.GetFileName(assignedImages[0].ImageLink.Replace("/EditedFiles", "/files")), "").Trim('/');
        var originalImages = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key).ToList();

        string fileUrl = originalImages.FirstOrDefault(m => m.StartsWith(directoryName + "/" + Path.GetFileNameWithoutExtension(assignedImages[0].ImageLink.Replace("EditedFiles", "files"))));
        List<string> images = new()
        {
            _awsSettings.CloudfrontImageUrl + "/" + fileUrl
        };

        if (assignedImages.Count >= 2)
        {
            fileUrl = originalImages.FirstOrDefault(m => m.StartsWith(directoryName + "/" + Path.GetFileNameWithoutExtension(assignedImages[1].ImageLink.Replace("EditedFiles", "files"))));
            images.Add(_awsSettings.CloudfrontImageUrl + "/" + fileUrl); // back image
        }

        if (assignedImages.Count > 2)
        {
            for (int i = 2; i < assignedImages.Count - 1; i++)
            {
                fileUrl = originalImages.FirstOrDefault(m => m.StartsWith(directoryName + "/" + Path.GetFileNameWithoutExtension(assignedImages[i].ImageLink.Replace("EditedFiles", "files"))));
                images.Add(_awsSettings.CloudfrontImageUrl + "/" + fileUrl); // fault images
            }

            fileUrl = originalImages.FirstOrDefault(m => m.StartsWith(directoryName + "/" + Path.GetFileNameWithoutExtension(assignedImages.Last().ImageLink.Replace("EditedFiles", "files"))));
            images.Add(_awsSettings.CloudfrontImageUrl + "/" + fileUrl); // label image
        }

        return images.Distinct().ToList();
    }

    /// <summary>
    /// Auto Assign Image
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> AutoAssignImage(Guid userId, Guid studioId, string date, IHeaderDictionary header)
    {

        bool isImageAssign = false;
        string returnMsg = "Images not found";
        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
        List<Guid> studiofromDetail = _databaseFormRepository.AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                && w.CreatedAt.Date == _date && !w.IsAutoAssignedImages)
            .Select(s => s.Id)
            .ToList();

        foreach (Guid id in studiofromDetail)
        {

            returnMsg = await assignedImagesByDatabaseFormIdAsync(id, header);
            if (string.IsNullOrEmpty(returnMsg))
            {
                isImageAssign = true;
                await SendImagesToAIstetic(id, null);
            }
        }

        if (isImageAssign)
        {
            return await new Result().SetSuccessAsync("Images are assigned successfully.");
        }
        else
            return await new Result().SetErrorAsync(returnMsg);
    }

    /// <summary>
    /// Get Assigned Images By DatabaseFormId
    /// </summary>
    /// <param name="id"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    private async Task<string> assignedImagesByDatabaseFormIdAsync(
        Guid id,
        IHeaderDictionary header)
    {
        string errorMsg = string.Empty;
        try
        {

            var query = _databaseFormRepository.AsNoTracking()
                .Include(i => i.StudioForm)
                .Include(i => i.StudioForm.Studio)
                .Include(i => i.DatabaseFormImages)
                .Where(w => w.Id == id).FirstOrDefault();

            var studioAddUpdateTime = _studioManagementTimeRepository.AsNoTracking()
                .Include(i => i.StudioForm)
                .Where(w => w.StudioFormId == query.StudioFormId).ToList();

            string folderName = GetFolderName(id);
            int progress = PercentageCalculate(folderName, false);
            if (progress <= 97)
            {
                return "Background remove image process not completed";
            }

            string directoryName = "EditedFiles/" + folderName;
            var poolImages = _awsStore.GetFiles(directoryName, _awsSettings)
                .Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", ""))
                .Where(m => !m.Contains("_Part_"))
                .ToList();
            if (poolImages != null)
                poolImages.Sort();


            var assignedImages = _databaseFormImagesRepository.AsNoTracking()
                .Where(w => w.DatabaseFormId == id)
                .Select(s => s.ImageLink.Replace("/files/", "").Replace("/EditedFiles/", ""))
                .ToList();


            List<DatabaseFormImages> ImageList = new List<DatabaseFormImages>();

            var filterData = poolImages.Where(w => !assignedImages.Contains(w)).ToList();
            if (filterData.Count > 0)
            {
                foreach (var timeItem in studioAddUpdateTime)
                {
                    //Get FolderName
                    try
                    {

                        foreach (var poolItem in filterData)
                        {
                            int index = poolItem.IndexOf('.');
                            if (index >= 0)
                            {
                                string fileName = (poolItem.Substring(0, index)).Split("/")[1];
                                if (!fileName.Contains("DONOTUSE") && fileName.Contains(query.StudioForm.Studio.BrandName))
                                {

                                    var splitDate = (fileName.Replace(query.StudioForm.Studio.BrandName + " ", "")).Split("-");
                                    var getDateTime = splitDate[0] + "-" + splitDate[1] + "-" + splitDate[2] + " " + splitDate[3] + ":" + splitDate[4] + ":" + splitDate[5];
                                    DateTime fileDate = DateTime.ParseExact(getDateTime.Trim(), "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                    string imageLink = "/EditedFiles/" + poolItem;
                                    bool isImageAssigned = _databaseFormImagesRepository.AsNoTracking().Any(m => m.ImageLink == imageLink);
                                    if (!isImageAssigned && fileDate >= timeItem.StartTime && fileDate <= timeItem.EndTime && fileName.Contains(query.StudioForm.Studio.BrandName))
                                    {
                                        DatabaseFormImages ImageList1 = new DatabaseFormImages()
                                        {
                                            DatabaseFormId = id,
                                            ImageName = poolItem.Split("/")[1],
                                            ImageLink = imageLink,
                                            CreatedAt = DateTime.Now,
                                            CreatedById = header == null ? _adminUserService.GetRishviAdminUserId() : DeserializeToken.GetLoggedInUserId(header)

                                        };
                                        ImageList.Add(ImageList1);

                                        await _databaseFormImagesRepository.AddAsync(ImageList1);
                                    }
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(ex.Message);
                    }
                }

                await _unitOfWork.CommitAsync();

                if (ImageList.Count > 0)
                {
                    DatabaseFormImages lastData = ImageList[ImageList.Count - 1];
                    lastData.IsSKUReference = true;
                    var entity = _databaseFormImagesRepository.AsNoTracking().Where(w => w.DatabaseFormId == lastData.DatabaseFormId && w.ImageName == lastData.ImageName && w.CreatedAt == lastData.CreatedAt).FirstOrDefault();
                    if (entity != null)
                    {
                        await _databaseFormImagesRepository.DeleteAsync(entity.Id);
                        DatabaseFormImages objImageList = new DatabaseFormImages()
                        {
                            DatabaseFormId = lastData.DatabaseFormId,
                            ImageName = lastData.ImageName,
                            ImageLink = lastData.ImageLink,
                            CreatedAt = lastData.CreatedAt,
                            CreatedById = lastData.CreatedById,
                            IsSKUReference = true

                        };
                        await _databaseFormImagesRepository.AddAsync(objImageList);
                        DatabaseForm databaseForm = _databaseFormRepository.AsNoTracking().Where(w => w.Id == lastData.DatabaseFormId).FirstOrDefault();
                        databaseForm.IsAutoAssignedImages = true;
                        await _databaseFormRepository.UpdateAsync(databaseForm);
                        await _unitOfWork.CommitAsync();
                    }
                }
                else
                    errorMsg = "Images not found";
            }
        }
        catch (Exception ex)
        {
            ErrorLog obj = new ErrorLog()
            {
                Name = "AssignImages - DatabaseFormId - " + id,
                Description = ex.Message
            };
            errorMsg = ex.Message;
            _errorLogService.CreateBySP(obj);
        }
        return errorMsg;
    }

    /// <summary>
    /// Get Image Files
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetImageFiles()
    {
        string directoryName = "img";
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_ftpSettings.FtpServer + directoryName);
        request.Credentials = new NetworkCredential(_ftpSettings.FtpUser, _ftpSettings.FtpPassword);

        var files = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();
        if (files == null)
        {
            return await new Result().SetErrorAsync("Directory is not exist.");
        }
        else
        {
            return await new Result().SetDataAsync(files);
        }
    }

    public async Task<Result> ExportDatabaseFromByGrouplistAsync(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header)
    {
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        DataSet ds = GetDatabaseFromByGrouplist(userId, studioId, date, loggedInUserId);
        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

        var result = await new Result().SetDataAsync(dynamicDt);
        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get Database Form By Group List
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="loggedInUserId"></param>
    /// <returns></returns>
    private DataSet GetDatabaseFromByGrouplist(
        Guid userId,
        Guid studioId,
        string date,
        Guid loggedInUserId)
    {
        DataSet ds = new DataSet();
        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd1 = new SqlCommand("sp_GetDatabaseForm", conn);
            cmd1.CommandType = CommandType.StoredProcedure;

            cmd1.Parameters.AddWithValue("@UserId", userId);
            cmd1.Parameters.AddWithValue("@studioId", studioId);
            cmd1.Parameters.AddWithValue("@date", date);
            cmd1.Parameters.AddWithValue("@exportedByUserId", loggedInUserId);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            da.Fill(ds);

            conn.Close();

        }
        return ds;
    }

    /// <summary>
    /// Import CSV File Into FTP
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="studioName"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ImportCSVFileIntoFtpAsync(
        Guid userId,
        Guid studioId,
        string date,
        string studioName,
        IHeaderDictionary header)
    {
        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var importConfigurationData = await _importConfigurationRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.StudioId == studioId);

        if (importConfigurationData == null || importConfigurationData.ImportId == 0)
        {
            return await new Result().SetErrorAsync("Import ConfigurationData is not exist with stdion: " + studioName);
        }

        DataSet ds = GetDatabaseFromByGrouplist(userId, studioId, date, Guid.Empty);

        if (ds.Tables.Count == 0)
            return await new Result().SetErrorAsync("Data not found.");
        DataTable dataTable = ds.Tables[0];
        List<string> headers = new List<string>();

        foreach (DataColumn col in dataTable.Columns)
        {
            headers.Add(col.ColumnName);
        }

        //Generate CSV file 
        StringBuilder marketPlaceCSVBuilder = new StringBuilder();
        marketPlaceCSVBuilder = createHeaders(marketPlaceCSVBuilder, headers);

        if (ds.Tables[0].Rows.Count == 0 || ds.Tables[0].Rows[0].ItemArray.Length == 0 || ds.Tables[0].Rows[0].ItemArray[1] == null)
            return await new Result().SetErrorAsync("Data not found.");

        foreach (DataRow item in ds.Tables[0].Rows)
        {
            var order = new List<string>();
            foreach (string column in headers)
            {
                var data = item[column].ToString();
                order.Add(data == null ? "" : data);

            }
            marketPlaceCSVBuilder = createRow(marketPlaceCSVBuilder, order.ToArray());
        }
        try
        {
            string remoteFilePath = "/Messina/ImportLWCSVFiles/" + studioName + ".csv";
            string ftpServer = "ftp://ftp.57b287e8b6339ba82fd7d96f6-18371.sites.k-hosting.co.uk";
            int ftpPort = 21;
            string ftpUsername = "rishviftp@staging.rishvi.co.uk";
            string ftpPassword = "FTPYk6kh8d=0BvA";

            UploadCsvContentToFTP(ftpServer, ftpUsername, ftpPassword, marketPlaceCSVBuilder.ToString(), remoteFilePath);

            if (importConfigurationData != null)
            {
                LinnworksMacroBaseStatic.AuthorizeByApplication(Guid.Parse(_linnworkAppCredentialSettings.Token), Guid.Parse(_linnworkAppCredentialSettings.ApplicationId), Guid.Parse(_linnworkAppCredentialSettings.ApplicationSecret));
                LinnworksMacroBaseStatic.Api.ImportExport.RunNowImport(importConfigurationData.ImportId);
                var studiofromDetail = _databaseFormRepository.AsNoTracking()
                    .Include(i => i.StudioForm)
                    .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                                                   && w.CreatedAt.Date == _date).ToList();

                if (studiofromDetail != null)
                {
                    // studiofromDetail
                    foreach (var studio in studiofromDetail)
                    {
                        studio.IsImportToLinnworks = true;
                        _databaseFormRepository.Update(studio);
                    }
                    await _unitOfWork.CommitAsync();
                }

            }
        }
        catch (Exception ex)
        {
            ex.ToString();
        }

        return await new Result().SetSuccessAsync("File upload successfully.");
    }

    /// <summary>
    /// Upload CSV Content to FTP
    /// </summary>
    /// <param name="ftpServer"></param>
    /// <param name="port"></param>
    /// <param name="ftpUsername"></param>
    /// <param name="ftpPassword"></param>
    /// <param name="csvContent"></param>
    /// <param name="remoteFilePath"></param>
    static void UploadCsvContentToFTP(
        string ftpServer,
        string ftpUsername,
        string ftpPassword,
        string csvContent,
        string remoteFilePath)
    {
        try
        {
            byte[] csvbytes = Encoding.UTF8.GetBytes(csvContent);
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpServer + remoteFilePath);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
            request.ContentLength = csvbytes.Length;
            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = false;

            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(csvbytes, 0, csvbytes.Length);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Create CSV Header
    /// </summary>
    /// <param name="csvBuilder"></param>
    /// <param name="columnsList"></param>
    /// <returns></returns>
    private static StringBuilder createHeaders(
        StringBuilder csvBuilder,
        List<string> columnsList)
    {
        bool isFirst = true;
        foreach (string c in columnsList)
        {
            if (!isFirst)
            {
                csvBuilder.Append(',');
            }
            csvBuilder.Append(string.Concat("\"", c.Replace("\"", "\"\""), "\""));
            isFirst = false;
        }
        csvBuilder.AppendLine();
        return csvBuilder;
    }

    /// <summary>
    /// Create CSV Row
    /// </summary>
    /// <param name="csvBuilder"></param>
    /// <param name="content"></param>
    /// <returns></returns>
    private static StringBuilder createRow(StringBuilder csvBuilder, string[] content)
    {
        bool isFirst = true;
        foreach (string c in content)
        {

            if (!isFirst)
            {
                csvBuilder.Append(',');
            }

            if (c != null)
                csvBuilder.Append(string.Concat("\"", c.Replace("\"", "\"\""), "\""));
            else
                csvBuilder.Append(string.Concat("\"", "", "\""));

            isFirst = false;
        }
        csvBuilder.AppendLine();

        return csvBuilder;
    }

    /// <summary>
    /// Get Folder Name
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public string GetFolderName(Guid databaseFormId)
    {
        var studiofromDetail = _databaseFormRepository
            .AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.Id == databaseFormId).Select(s => new { studioId = s.StudioForm.StudioId, CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy") })
            .FirstOrDefault();

        var studioName = _lookUpRepository.AsNoTracking().FirstOrDefault(w => w.Id == studiofromDetail.studioId).BrandName;
        return studioName + "_" + studiofromDetail.CreatedDate;
    }

    /// <summary>
    /// Add Database Form Do Not Use Image
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> DoNotUseDatabaseFormImageAsync(
        DatabaseFormDoNotUseImageDto dto,
        IHeaderDictionary header)
    {
        try
        {
            var result = await _databaseFormDoNotUseImageValidator.ValidateResultAsync(dto);
            if (!result.Success)
            {
                return result;
            }
            if (dto.ImageLink == null || dto.ImageLink.Count == 0)
            {
                return await new Result().SetErrorAsync("Please select images.");
            }
            var studiofromDetail = _databaseFormRepository
                .AsNoTracking()
                .Include(i => i.StudioForm)
                .Where(w => w.Id == dto.DatabaseFormId).Select(s => new { studioId = s.StudioForm.StudioId, CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy") })
                .FirstOrDefault();

            var folderName = GetFolderName(dto.DatabaseFormId);

            foreach (var item in dto.ImageLink)
            {
                var entity = _mapper.Map<DatabaseFormDoNotUseImages>(dto);
                entity.ImageLink = item;
                entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
                entity.FolderName = folderName;
                await _databaseFormDoNotUseImagesRepository.AddAsync(entity);
            }
            await _unitOfWork.CommitAsync();
            await result.SetSuccessAsync(Messages.RecordSaved);
            return result;

        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Recover Database Forms List
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> RecoverDatabaseFormsListAsync(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {

            var data = _databaseFormRepository
                .AsNoTracking()
                .Include(i => i.StudioForm)
                .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                    && w.CreatedAt.Date == _date && w.IsDelete)
                .ToList();

            foreach (var item in data)
            {
                item.IsDelete = false;
                await _databaseFormRepository.UpdateAsync(item);
            }
            await _unitOfWork.CommitAsync();
        }

        return await new Result().SetSuccessAsync("Data is recovered successfully.");
    }

    /// <summary>
    /// Delete Database Forms Group List
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> DeleteDatabaseFormsGroupListAsync(
        Guid userId,
        Guid studioId,
        string date,
        IHeaderDictionary header)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var data = _databaseFormRepository
            .AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId && w.CreatedAt.Date == _date).ToList();

        foreach (var item in data)
        {
            item.IsDelete = true;
            await _databaseFormRepository.UpdateAsync(item);
        }
        await _unitOfWork.CommitAsync();
        return await new Result().SetSuccessAsync("Group is deleted successfully");
    }


    /// <summary>
    /// Remove Background Singel Image
    /// </summary>
    /// <param name="folderName"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public async Task<Result> RemoveBackGroundSingelImage(string folderName, string fileName)
    {
        var message = await RemoveBackGroundSingelImageAsync(folderName, fileName, "RemoveBackGroundSingelImag");

        if (message == "Success")
            return await new Result().SetSuccessAsync("Removed background Singel Image successfully.");
        else
            return await new Result().SetErrorAsync(message);
    }

    /// <summary>
    /// Remove Background Images
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public async Task<Result> RemoveBackGroundImages(Guid userId, Guid studioId, string date)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var studiofromDetail = _databaseFormRepository
            .AsNoTracking()
            .Include(i => i.StudioForm)
            .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                && w.CreatedAt.Date == _date)
            .Select(s => new { studioId = s.StudioForm.StudioId, CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy") })
            .FirstOrDefault();


        var studioName = _lookUpRepository.AsNoTracking().FirstOrDefault(w => w.Id == studiofromDetail.studioId).BrandName;
        string folderName = studioName + "_" + studiofromDetail.CreatedDate;

        var message = await RemoveBackGroundImagesAsync(folderName, "RemoveBackGroundImages");

        if (message == "Success")
            return await new Result().SetSuccessAsync("Removed background successfully.");
        else
            return await new Result().SetErrorAsync(message);
    }

    /// <summary>
    /// Remove All Background Images
    /// </summary>
    /// <returns></returns>
    public Result RemoveAllBackGroundImages()
    {
        try
        {
            var studiofromDetails = _databaseFormRepository.AsNoTracking()
                .Include(i => i.StudioForm)
                .Where(w => !w.StudioForm.IsDelete && w.StudioForm.IsActive && !w.StudioForm.IsBackgroundRemoveImageProcessed)
                .GroupBy(g => new
                {
                    g.StudioForm.Studio.Id,
                    g.StudioForm.Studio.BrandName,
                    g.CreatedAt.Date,
                })
                .Select(s => new { studioId = s.Key.Id, brandName = s.Key.BrandName, CreatedDate = s.Key.Date.ToString("dd-MM-yyyy") }).ToList();

            int i = 1;
            foreach (var studioForm in studiofromDetails)
            {
                string folderName = studioForm.brandName + "_" + studioForm.CreatedDate;
                string directoryName = "files/" + folderName;
                var originalImages = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();
                if (originalImages == null) { }
                else
                {
                    string editableDirectoryName = "EditedFiles/" + folderName;
                    var editableImages = _awsStore.GetFiles(editableDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();

                    var filterdData = originalImages.Where(w => !editableImages.Select(s => Path.GetFileNameWithoutExtension(s)).Contains(Path.GetFileNameWithoutExtension(w)));
                    List<string> errorFiles = new List<string>();

                    int imageCount = 0;
                    foreach (var item in filterdData)
                    {
                        try
                        {
                            if (!item.Contains(".db"))
                            {
                                string backgroundImageApiVersion;
                                if (imageCount < 2)
                                {
                                    // First two images use v3
                                    backgroundImageApiVersion = "v4";
                                }
                                else
                                {
                                    // Remaining images use v2
                                    backgroundImageApiVersion = "v4";
                                }

                                var companyForCreation = new
                                {
                                    url = _awsSettings.CloudfrontImageUrl + "/files/" + item,
                                    width = _removeBackgroundSettings.Width,
                                    height = _removeBackgroundSettings.Height,
                                    bucketName = _awsSettings.AwsBucketName,
                                    extension = _removeBackgroundSettings.Extension,
                                    maxsize = _removeBackgroundSettings.Maxsize,
                                    python_endpoint = backgroundImageApiVersion
                                };
                                var company = Newtonsoft.Json.JsonConvert.SerializeObject(companyForCreation);
                                _awsSqsHelper.SendMessageAsync(company, _awsSettings, _awsSettings.AwsSqsUrl);

                                i++;
                                imageCount++;
                            }
                        }
                        catch (Exception ex)
                        {
                            errorFiles.Add(item);
                            ErrorLog obj = new ErrorLog()
                            {
                                Name = "RemoveBackGroundImage - " + "Cron-RemoveAllBackGroundImages" + " - HttpClient request ",
                                Description = ex.Message
                            };
                            _errorLogService.CreateBySP(obj);
                        }
                    }

                    if (filterdData.Any() || (originalImages.Count > 0 && originalImages.Count == editableImages.Count) || !filterdData.Any())
                    {
                        DateTime _date = DateTime.ParseExact(studioForm.CreatedDate, "dd-MM-yyyy", CultureInfo.InvariantCulture).Date;
                        //update flag in studio form
                        List<StudioForm> data = _studioFormRepository.AsNoTracking().Where(w => w.StudioId == studioForm.studioId && w.CreatedAt.Date == _date).ToList();
                        foreach (StudioForm item in data)
                        {
                            item.IsBackgroundRemoveImageProcessed = true;
                            _studioFormRepository.Update(item);
                        }
                        _unitOfWork.Commit();
                    }
                }
                if (i > 1000)
                {
                    return new Result().SetSuccess("Removed background successfully.");
                }
            }
            return new Result().SetSuccess("Removed background successfully.");
        }
        catch (Exception ex)
        {
            return new Result().SetError(ex.Message);
        }
    }

    /// <summary>
    /// Remove Background Images By Id
    /// </summary>
    /// <param name="databaseFormId"></param>
    /// <returns></returns>
    public async Task<Result> RemoveBackGroundImagesById(Guid databaseFormId)
    {
        var folderName = GetFolderName(databaseFormId);

        var message = await RemoveBackGroundImagesAsync(folderName, "RemoveBackGroundImagesById");

        if (message == "Success")
            return await new Result().SetSuccessAsync("Removed background successfully.");
        else
            return await new Result().SetErrorAsync(message);
    }

    /// <summary>
    /// Remove Background Singel Image
    /// </summary>
    /// <param name="folderName"></param>
    /// <param name="fileName"></param>
    /// <param name="methodCallingFrom"></param>
    /// <returns></returns>
    private async Task<string> RemoveBackGroundSingelImageAsync(
        string folderName,
        string fileName,
        string methodCallingFrom)
    {
        try
        {
            string combineFolderAndFilePath = string.Format("{0}/{1}", folderName, fileName);
            try
            {
                // Count existing processed images in the folder to determine API version
                string editableDirectoryName = "EditedFiles/" + folderName;
                var editableImages = _awsStore.GetFiles(editableDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();
                int processedImageCount = editableImages?.Count ?? 0;

                // Determine API version based on processed image count for this folder
                string backgroundImageApiVersion;
                if (processedImageCount < 2)
                {
                    // First two images use v3
                    backgroundImageApiVersion = "v4";
                }
                else
                {
                    // Remaining images use v2
                    backgroundImageApiVersion = "v4";
                }
                var companyForCreation = new
                {
                    url = _awsSettings.CloudfrontImageUrl + "/files/" + combineFolderAndFilePath,
                    width = _removeBackgroundSettings.Width,
                    height = _removeBackgroundSettings.Height,
                    bucketName = _awsSettings.AwsBucketName
                };
                var company = Newtonsoft.Json.JsonConvert.SerializeObject(companyForCreation);
                var requestContent = new StringContent(company, Encoding.UTF8, "application/json");
                await AddSystemLog("RemoveBackgroundImage - Request", company);
                HttpClient _httpClient = new HttpClient() { BaseAddress = new Uri(_removeBackgroundSettings.EndPointBaseAddress1) };
                var endpoint = await GetBackgroundRemoveEndpoint(backgroundImageApiVersion);
                var response = await _httpClient.PostAsync(endpoint, requestContent);
                await AddSystemLog("RemoveBackgroundImage - Response", await response.Content.ReadAsStringAsync());

            }
            catch (Exception ex)
            {
                ErrorLog obj = new ErrorLog()
                {
                    Name = "RemoveBackGroundSingeImage - " + methodCallingFrom + " - HttpClient request ",
                    Description = ex.Message
                };
                _errorLogService.CreateBySP(obj);

            }

            return "Success";

        }
        catch (Exception ex)
        {
            ErrorLog obj = new ErrorLog()
            {
                Name = "RemoveBackGroundImage - " + methodCallingFrom + " - FTP Request",
                Description = ex.Message
            };
            _errorLogService.CreateBySP(obj);
            return ex.Message;
        }
    }

    /// <summary>
    /// Remove Background Images
    /// </summary>
    /// <param name="folderName"></param>
    /// <param name="methodCallingFrom"></param>
    /// <returns></returns>
    private async Task<string> RemoveBackGroundImagesAsync(
        string folderName,
        string methodCallingFrom)
    {
        try
        {


            string directoryName = "files/" + folderName;
            var originalImages = _awsStore.GetFiles(directoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();

            if (originalImages == null) { }
            else
            {
                string editableDirectoryName = "EditedFiles/" + folderName;
                var editableImages = _awsStore.GetFiles(editableDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();

                var filterdData = originalImages.Where(w => !editableImages.Select(s => Path.GetFileNameWithoutExtension(s)).Contains(Path.GetFileNameWithoutExtension(w)));
                List<string> errorFiles = new List<string>();
                int imageCount = 0;
                foreach (var item in filterdData)
                {
                    try
                    {
                        if (!item.Contains(".db"))
                        {
                            // Determine API version based on image count for this folder
                            string backgroundImageApiVersion = "v4";
                            var companyForCreation = new
                            {
                                url = _awsSettings.CloudfrontImageUrl + "/files/" + item,
                                width = _removeBackgroundSettings.Width,
                                height = _removeBackgroundSettings.Height,
                                bucketName = _awsSettings.AwsBucketName,
                                extension = _removeBackgroundSettings.Extension,
                                maxsize = _removeBackgroundSettings.Maxsize,
                                python_endpoint = backgroundImageApiVersion
                            };
                            var company = Newtonsoft.Json.JsonConvert.SerializeObject(companyForCreation);

                            await _awsSqsHelper.SendMessageAsync(company, _awsSettings, _awsSettings.AwsSqsUrl);
                            imageCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorFiles.Add(item);
                        ErrorLog obj = new ErrorLog()
                        {
                            Name = "RemoveBackGroundImage - " + methodCallingFrom + " - HttpClient request ",
                            Description = ex.Message
                        };
                        _errorLogService.CreateBySP(obj);
                    }
                }
            }
            return "Success";
        }
        catch (Exception ex)
        {
            ErrorLog obj = new ErrorLog()
            {
                Name = "RemoveBackGroundImage - " + methodCallingFrom + " - FTP Request",
                Description = ex.Message
            };
            _errorLogService.CreateBySP(obj);
            return ex.Message;
        }
    }

    /// <summary>
    /// Add System Log
    /// </summary>
    /// <param name="moduleName"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    private async Task AddSystemLog(string moduleName, string message)
    {
        SystemLog obj = new SystemLog()
        {
            ModuleName = moduleName,
            Message = message,
            IsError = false
        };

        await _systemLogService.CreateAsync(obj);
    }

    /// <summary>
    /// Create FTP Folder
    /// </summary>
    /// <param name="folderUrl"></param>
    /// <param name="ftpSetting"></param>
    /// <returns></returns>
    private async Task CreateFTPFolder(string folderUrl)
    {
        try
        {
            FtpWebRequest request3 = (FtpWebRequest)WebRequest.Create(folderUrl);
            request3.Credentials = new NetworkCredential(_ftpSettings.FtpUser, _ftpSettings.FtpPassword);
            request3.Method = WebRequestMethods.Ftp.MakeDirectory;
            request3.KeepAlive = false;
            using (var respFolder = await request3.GetResponseAsync() as FtpWebResponse) { }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Get DatabaseForm by Id for review
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdForReviewAsync(Guid id)
    {
        var databaseFormReviewDto = new DatabaseFormReviewDto();

        if (id == Guid.Empty)
        {
            return await new Result().SetDataAsync(databaseFormReviewDto);
        }

        databaseFormReviewDto = await _databaseFormRepository
            .AsNoTracking()
            .Where(w => w.Id == id)
            .Include(i => i.Brand)
            .Include(i => i.Gender)
            .Include(i => i.Category)
            .Include(i => i.EbayCategory)
            .Include(i => i.Condition)
            .Include(i => i.Size)
            .Include(i => i.ItemType)
            .Include(i => i.FabricsFitsType)
            .Include(i => i.FeaturesType)
            .Include(i => i.Pattern)
            .Include(i => i.Colour)
            .Include(i => i.StudioForm)
            .Include(i => i.User)
            .Include(i => i.ShoeShaftStyle)
            .Include(i => i.ToeShape)
            .Include(i => i.StudioForm)
            .Select(s => new DatabaseFormReviewDto()
            {
                Id = s.Id,
                DatabaseFormTitle = s.DatabaseFormTitle,
                SKU = s.SKU,
                Price = s.Price,
                ConsignmentId = s.ConsignmentId,
                Brand = s.Brand.BrandName,
                BrandId = s.BrandId,
                IsBrandIdAIData = s.IsBrandIdAIData,
                Gender = s.Gender.BrandName,
                GenderId = s.GenderId,
                IsGenderIdAIData = s.IsGenderIdAIData,
                Category = s.Category.BrandName,
                CategoryId = s.CategoryId,
                IsCategoryIdAIData = s.IsCategoryIdAIData,
                EbayCategory = s.EbayCategory.EbayCategoryName,
                EbayCategoryId = s.EbayCategoryId,
                IsEbayCategoryIdAIData = s.IsEbayCategoryIdAIData,
                ItemType = s.ItemType.ItemName,
                ItemTypeId = s.ItemTypeId,
                IsItemTypeIdAIData = s.IsItemTypeIdAIData,
                Colour = s.Colour.BrandName,
                ColourId = s.ColourId,
                IsColourIdAIData = s.IsColourIdAIData,
                PatternId = s.PatternId,
                IsPatternIdAIData = s.IsPatternIdAIData,
                MaterialId = s.MaterialId,
                IsMaterialIdAIData = s.IsMaterialIdAIData,
                ModelId = s.ModelId,
                IsModelIdAIData = s.IsModelIdAIData,
                StyleId = s.StyleId,
                IsStyleIdAIData = s.IsStyleIdAIData,

                ShoeShaftStyleId = s.ShoeShaftStyleId,
                IsShoeShaftStyleIdAIData = s.IsShoeShaftStyleIdAIData,

                ToeShapeId = s.ToeShapeId,
                IsToeShapeIdAIData = s.IsToeShapeIdAIData,

                FabricTypeId = s.FabricTypeId,
                IsFabricTypeIdAIData = s.IsFabricTypeIdAIData,
                FitId = s.FitId,
                IsFitIdAIData = s.IsFitIdAIData,
                ClouserId = s.ClouserId,
                IsClourserIdAIData = s.IsClourserIdAIData,
                NecklineId = s.NecklineId,
                IsNecklineIdAIData = s.IsNecklineIdAIData,
                SleeveLengthId = s.SleeveLengthId,
                IsSleeveLengthIdAIData = s.IsSleeveLengthIdAIData,
                DescriptionLabel = s.DescriptionLabel,
                DescriptionLabelIds = s.DescriptionLabelIds,
                IsDescriptionLabelIdsAIData = s.IsDescriptionLabelIdsAIData,
                Notes = s.Notes,
                NotesIds = s.NotesIds,
                AdditionalConditionRemark = s.AdditionalConditionRemark,
                ConditionCommentIds = s.ConditionCommentIds,
                FeaturesTypeId = s.FeaturesTypeId,
                FabricsFitsTypeId = s.FabricsFitsTypeId,
                RRP = s.RRP,
                UPC = s.UPC,
                Quantity = s.Quantity,
                SizeId = s.SizeId,
                SizeTitle = s.SizeTitle,
                LabelSizeDifferFromMeasurmentAndFit = s.LabelSizeDifferFromMeasurmentAndFit,
                OtherMaterial = s.OtherMaterial,
                FeaturesIds = s.FeaturesIds,
                AccentsIds = s.AccentsIds,
                ConditionId = s.ConditionId,
                FeaturesType = s.FeaturesType.FeatureName,
                FabricsFitsType = s.FabricsFitsType.FabricsFitsName,
                IsCompleted = s.DatabaseFormStatus == DatabaseFormStatus.Completed,
                IsReviewed = s.IsReview,
                IsMovedToCollectItems = s.IsMovedToCollectItems,
                StudioId = s.StudioForm.StudioId,
                UserId = s.UserId,
                CreatedAt = s.CreatedAt
            })
            .FirstOrDefaultAsync();

        databaseFormReviewDto.KeyValueForDescription = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(databaseFormReviewDto.DescriptionLabelIds))
        {
            var data = databaseFormReviewDto.DescriptionLabelIds.Split(',');

            foreach (var d in data)
            {
                var desc = _descriptionLabelRepository.GetById(new Guid(d));
                if (desc != null)
                {
                    databaseFormReviewDto.KeyValueForDescription.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(desc.Id),
                        Value = Convert.ToString(desc.DescriptionLabelName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(databaseFormReviewDto.DescriptionLabel))
        {
            var result = databaseFormReviewDto.DescriptionLabel.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                databaseFormReviewDto.KeyValueForDescription.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            databaseFormReviewDto.DescriptionLabel = string.Empty;
        }

        databaseFormReviewDto.KeyValueForConditionComment = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(databaseFormReviewDto.ConditionCommentIds))
        {
            var data = databaseFormReviewDto.ConditionCommentIds.Split(',');

            foreach (var d in data)
            {
                var comments = _conditionCommentRepository.GetById(new Guid(d));
                if (comments != null)
                {
                    databaseFormReviewDto.KeyValueForConditionComment.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(comments.Id),
                        Value = Convert.ToString(comments.ConditionCommentName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(databaseFormReviewDto.AdditionalConditionRemark))
        {
            var result = databaseFormReviewDto.AdditionalConditionRemark.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                databaseFormReviewDto.KeyValueForConditionComment.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;

            }

            databaseFormReviewDto.AdditionalConditionRemark = string.Empty;
        }

        databaseFormReviewDto.KeyValueForNotes = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(databaseFormReviewDto.NotesIds))
        {
            var data = databaseFormReviewDto.NotesIds.Split(',');

            foreach (var d in data)
            {
                var note = _notesRepository.GetById(new Guid(d));
                if (note != null)
                {
                    databaseFormReviewDto.KeyValueForNotes.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(note.Id),
                        Value = Convert.ToString(note.NoteName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(databaseFormReviewDto.Notes))
        {
            var result = databaseFormReviewDto.Notes.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                databaseFormReviewDto.KeyValueForNotes.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            databaseFormReviewDto.Notes = string.Empty;
        }

        databaseFormReviewDto.CategoryOptions = new List<DatabaseFormCategoryOptionReviewDto>();
        var categoryOptions = _databaseFormCategoryOptionDetailRepository
            .AsNoTracking()
            .Include(i => i.CategoryOption).OrderBy(x => x.CategoryOption.ShortOrder)
            .Where(w => w.DatabaseFormId == databaseFormReviewDto.Id).ToList();

        if (categoryOptions.Count != 0)
        {
            foreach (var item in categoryOptions)
            {
                var databaseCategoryOption = new DatabaseFormCategoryOptionReviewDto()
                {
                    Id = item.Id,
                    CategoryOptionId = item.CategoryOptionId,
                    CategoryOptionName = item.CategoryOption.CategoryOptionName,
                    CategoryOptionValue = item.CategoryOptionValue,
                    IsAiData = item.IsAIData
                };
                databaseFormReviewDto.CategoryOptions.Add(databaseCategoryOption);
            }
        }

        databaseFormReviewDto.Images = new List<DatabaseFormImagesReviewDto>();
        var images = _databaseFormImagesRepository.AsNoTracking()
            .Where(w => w.DatabaseFormId == databaseFormReviewDto.Id).ToList();

        if (images.Count != 0)
        {
            foreach (var item in images)
            {
                var databaseImage = new DatabaseFormImagesReviewDto()
                {
                    ImageLink = item.ImageLink,
                    IsSKUReference = item.IsSKUReference
                };

                databaseFormReviewDto.Images.Add(databaseImage);
            }
        }


        databaseFormReviewDto.BrandTags = databaseFormReviewDto.BrandId.HasValue
            ? await _brandTagsAdminService.GetTagsByBrandId(databaseFormReviewDto.BrandId.Value)
            : new List<string>();

        databaseFormReviewDto.EbayPricing = await
            GetEbayPricing(databaseFormReviewDto.BrandId, databaseFormReviewDto.GenderId, databaseFormReviewDto.EbayCategoryId, databaseFormReviewDto.Id);

        databaseFormReviewDto.AisteticData = await
            _aisteticDataRepository.Get().FirstOrDefaultAsync(m => m.DatabaseFormId == id);

        if (databaseFormReviewDto.AisteticData == null)
        {
            databaseFormReviewDto.AisteticData = new AisteticData
            {
                EbayCategory = string.Empty,
                Accents = string.Empty,
                Brand = string.Empty,
                Category = string.Empty,
                Closure = string.Empty,
                FabricType = string.Empty,
                Features = string.Empty,
                Fit = string.Empty,
                Gender = string.Empty,
                ItemType = string.Empty,
                Material = string.Empty,
                Model = string.Empty,
                Neckline = string.Empty,
                Pattern = string.Empty,
                SleeveLength = string.Empty,
                Style = string.Empty
            };
        }
        return await new Result().SetDataAsync(databaseFormReviewDto);
    }

    /// <summary>
    /// Review the database form.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ReviewDatabaseFormAsync(
        ReviewDateDto dto,
        IHeaderDictionary header)
    {
        try
        {
            dto ??= new ReviewDateDto();

            var result = await _databaseFormReviewValidator.ValidateResultAsync(dto);
            if (!result.Success)
            {
                return result;
            }


            string descriptionLabelStr = dto.DescriptionLabel;
            if (CheckDuplicatesForDescriptionLabel(dto.DescriptionLabelIds, descriptionLabelStr))
                return await new Result().SetErrorAsync("Duplicate value in Description Label");

            string notesLabelStr = dto.Notes;
            if (CheckDuplicatesForNotes(dto.NotesIds, notesLabelStr))
                return await new Result().SetErrorAsync("Duplicate value in Notes Label");

            string conditionCommentStr = dto.AdditionalConditionRemark;
            if (CheckDuplicatesForConditionComment(dto.ConditionCommentIds, conditionCommentStr))
                return await new Result().SetErrorAsync("Duplicate value in .Condition Comment");

            if (!string.IsNullOrEmpty(descriptionLabelStr))
            {
                var desc = descriptionLabelStr.ToLower().Split('|');
                if (CheckforDuplicates(desc))
                    return await new Result().SetErrorAsync("Duplicate value in Description Label");
            }

            var entity = await _databaseFormRepository.AsNoTracking()
                .FirstAsync(s => s.Id == dto.Id);

            if (entity != null)
            {
                entity.BrandReviewError = entity.BrandReviewError
                    ? entity.BrandReviewError
                    : entity.BrandId != dto.BrandId;

                entity.SizeReviewError = entity.SizeReviewError
                    ? entity.SizeReviewError
                    : (entity.SizeId != dto.SizeId.Value || entity.SizeTitle != dto.SizeTitle || entity.DescriptionLabel != dto.DescriptionLabel || entity.DescriptionLabelIds != dto.DescriptionLabelIds);

                entity.GenderReviewError = entity.GenderReviewError
                    ? entity.GenderReviewError
                    : entity.GenderId != dto.GenderId;

                entity.TypeReviewError = entity.TypeReviewError
                    ? entity.TypeReviewError
                    : (entity.FabricsFitsTypeId != dto.FabricsFitsTypeId || entity.ItemTypeId != dto.ItemTypeId || entity.FeaturesTypeId != dto.FeaturesTypeId);

                entity.ModelReviewError = entity.ModelReviewError
                    ? entity.ModelReviewError
                    : entity.ModelId != dto.ModelId;

                entity.FabricTypeReviewError = entity.FabricTypeReviewError
                    ? entity.FabricTypeReviewError
                    : entity.FabricTypeId != dto.FabricTypeId;

                entity.OtherReviewError = entity.OtherReviewError
                    ? entity.OtherReviewError
                    : (entity.Price != dto.Price || entity.ConsignmentId != dto.ConsignmentId || entity.UPC != dto.UPC || entity.ConditionId != dto.ConditionId || entity.PatternId != dto.PatternId ||
                        entity.ColourId != dto.ColourId || entity.ClouserId != dto.ClouserId || entity.MaterialId != dto.MaterialId || entity.AdditionalConditionRemark != dto.AdditionalConditionRemark ||
                        entity.StyleId != dto.StyleId || entity.SKU != dto.SKU || entity.RRP != dto.RRP || entity.CategoryId != dto.CategoryId || entity.EbayCategoryId != dto.EbayCategoryId ||
                        entity.FeaturesIds != dto.FeaturesIds || entity.AccentsIds != dto.AccentsIds || entity.FitId != dto.FitId || entity.NecklineId != dto.NecklineId || entity.SleeveLengthId != dto.SleeveLengthId ||
                        entity.Notes != dto.Notes || entity.LabelSizeDifferFromMeasurmentAndFit != dto.LabelSizeDifferFromMeasurmentAndFit || entity.OtherMaterial != dto.OtherMaterial || entity.NotesIds != dto.NotesIds);

                entity.SizeId = dto.SizeId.Value;

                entity.SizeTitle = dto.SizeTitle;

                entity.DatabaseFormTitle = dto.DatabaseFormTitle;

                entity.DescriptionLabel = dto.DescriptionLabel;

                entity.IsReview = dto.IsReviewed;

                entity.ReviewTime = dto.IsReviewed
                    ? DateTime.Now
                    : null;

                entity.ReviewById = dto.IsReviewed
                    ? DeserializeToken.GetLoggedInUserId(header)
                    : null;

                entity.Id = dto.Id;
                entity.Price = dto.Price;
                entity.ConsignmentId = dto.ConsignmentId;
                entity.UPC = dto.UPC;
                entity.SizeId = dto.SizeId;
                entity.SizeTitle = dto.SizeTitle;
                entity.DescriptionLabel = dto.DescriptionLabel;
                entity.FabricTypeId = dto.FabricTypeId;
                entity.ConditionId = dto.ConditionId;
                entity.PatternId = dto.PatternId;
                entity.ColourId = dto.ColourId;
                entity.ClouserId = dto.ClouserId;
                entity.MaterialId = dto.MaterialId;
                entity.AdditionalConditionRemark = dto.AdditionalConditionRemark;
                entity.FeaturesTypeId = dto.FeaturesTypeId;
                entity.ItemTypeId = dto.ItemTypeId;
                entity.FabricsFitsTypeId = dto.FabricsFitsTypeId;
                entity.ModelId = dto.ModelId;
                entity.StyleId = dto.StyleId;
                entity.SKU = dto.SKU;
                entity.BrandId = dto.BrandId;
                entity.Quantity = dto.Quantity;
                entity.RRP = dto.RRP;
                entity.GenderId = dto.GenderId;
                entity.CategoryId = dto.CategoryId;
                entity.EbayCategoryId = dto.EbayCategoryId;
                entity.FeaturesIds = dto.FeaturesIds;
                entity.AccentsIds = dto.AccentsIds;
                entity.FitId = dto.FitId;
                entity.NecklineId = dto.NecklineId;
                entity.SleeveLengthId = dto.SleeveLengthId;
                entity.ShoeShaftStyleId = dto.ShoeShaftStyleId;
                entity.ToeShapeId = dto.ToeShapeId;
                entity.Notes = dto.Notes;
                entity.LabelSizeDifferFromMeasurmentAndFit = dto.LabelSizeDifferFromMeasurmentAndFit;
                entity.OtherMaterial = dto.OtherMaterial;
                entity.ConditionCommentIds = dto.ConditionCommentIds;
                entity.DescriptionLabelIds = dto.DescriptionLabelIds;
                entity.NotesIds = dto.NotesIds;

                if (entity.DatabaseFormStatus == DatabaseFormStatus.Completed)
                {
                    if (!entity.CompletedById.HasValue)
                    {
                        entity.CompletedById = entity.CompletedById.HasValue ? DeserializeToken.GetLoggedInUserId(header) : null;
                        entity.CompletedTime = entity.CompletedById.HasValue ? DateTime.Now : null;
                    }
                    await _databaseFormRepository.UpdateAsync(entity);

                    var categoryOptionsDelete = _databaseFormCategoryOptionDetailRepository
                        .AsNoTracking()
                        .Where(s => s.DatabaseFormId == dto.Id)
                        .ToList();

                    foreach (var category in categoryOptionsDelete)
                    {
                        await _databaseFormCategoryOptionDetailRepository.DeleteAsync(category.Id);
                    }

                    foreach (var item in dto.CategoryOptions)
                    {
                        var findDatabaseCategoryOption = _databaseFormCategoryOptionDetailRepository
                            .AsNoTracking()
                            .FirstOrDefault(s => s.DatabaseFormId == dto.Id && s.Id == item.Id);

                        if (findDatabaseCategoryOption != null)
                        {
                            findDatabaseCategoryOption.CategoryOptionValue = item.CategoryOptionValue;

                            await _databaseFormCategoryOptionDetailRepository.UpdateAsync(findDatabaseCategoryOption);
                        }
                        else
                        {
                            var databaseCategoryOption = new DatabaseFormCategoryOptionDetail()
                            {
                                DatabaseFormId = entity.Id,
                                CategoryOptionId = item.CategoryOptionId,
                                CategoryOptionValue = item.CategoryOptionValue,
                                CreatedById = DeserializeToken.GetLoggedInUserId(header)
                            };

                            await _databaseFormCategoryOptionDetailRepository.AddAsync(databaseCategoryOption);
                        }
                    }

                    var timeEntity = new DatabaseFormReviewTimeManagement()
                    {
                        StartTime = dto.StartTime,
                        EndTime = dto.EndTime,
                        DatabaseFormId = dto.Id,
                        CreatedById = DeserializeToken.GetLoggedInUserId(header)
                    };
                    await _reviewTimeManagementRepository.AddAsync(timeEntity);
                }
                else
                {
                    await _databaseFormRepository.UpdateAsync(entity);
                }
                await _unitOfWork.CommitAsync();
                return await new Result().SetSuccessAsync(entity.IsReview ? "Database Form Reviewed Successfully." : Messages.RecordSaved);
            }
            else
            {
                return await new Result().SetErrorAsync("Database Form Not Found.");
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Resize the image.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> resizeDatabaseFormImageAsync(
        DatabaseFormDoNotUseImageDto dto,
        IHeaderDictionary header)
    {
        try
        {
            string reFileName = dto.ImageLink[0].Replace("EditedFiles", "files");
            string[] spArray = reFileName.Split("/");
            string fPath = spArray[spArray.Length - 3] + "/" + spArray[spArray.Length - 2];
            string fileNamewithoutExtension = Path.GetFileNameWithoutExtension(reFileName);
            string ext = await _awsStore.GetFileExtension(fPath, fileNamewithoutExtension, _awsSettings);
            if (ext != "")
            {
                var resizeImageObj = new
                {
                    url = Path.ChangeExtension(dto.ImageLink[0].Replace("EditedFiles", "files"), ext),
                    width = _removeBackgroundSettings.Width,
                    height = _removeBackgroundSettings.Height,
                    bucketName = _awsSettings.AwsBucketName,
                    extension = _removeBackgroundSettings.Extension,
                    maxsize = _removeBackgroundSettings.Maxsize
                };
                var resizeObj = Newtonsoft.Json.JsonConvert.SerializeObject(resizeImageObj);
                var requestContent = new StringContent(resizeObj, Encoding.UTF8, "application/json");
                HttpClient _httpClient = new HttpClient() { BaseAddress = new Uri(_removeBackgroundSettings.EndPointBaseAddress1) };
                var response = await _httpClient.PostAsync(_removeBackgroundSettings.ResizeEndpoint, requestContent);
                if (response.IsSuccessStatusCode)
                {
                    var stringCropResponse = await response.Content.ReadAsStringAsync();
                    var cropResponse = JsonConvert.DeserializeObject<DatabaseFormCropImageDto>(stringCropResponse);

                    string[] splitURL = dto.ImageLink[0].Split("/");
                    string folderName = splitURL[splitURL.Length - 2];
                    string fileName2 = splitURL[splitURL.Length - 1];

                    var deleteFileName = Path.Combine("EditedFiles", folderName, fileName2);
                    if (deleteFileName != cropResponse.image)
                        await _awsStore.DeleteImage(deleteFileName, _awsSettings);

                    return await new Result().SetSuccessAsync("Resized successfully.");
                }
                else
                {
                    return await new Result().SetErrorAsync(response.ReasonPhrase.ToString());
                }
            }
            else
                return await new Result().SetErrorAsync("File not found");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Crop the image.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    public async Task<Result> cropImageAsync(CropImageDto dto, IHeaderDictionary header, string from)
    {
        try
        {
            string[] splitURL = dto.ImageLink.Split("/");
            var cropImageObj = new
            {
                url = _awsSettings.CloudfrontImageUrl + dto.ImageLink,
                width = _removeBackgroundSettings.Width,
                height = _removeBackgroundSettings.Height,
                bucketName = _awsSettings.AwsBucketName,
                extension = _removeBackgroundSettings.Extension,
                byteimage = dto.editedImage,
                maxsize = _removeBackgroundSettings.Maxsize
            };
            var cropObj = Newtonsoft.Json.JsonConvert.SerializeObject(cropImageObj);
            var requestContent = new StringContent(cropObj, Encoding.UTF8, "application/json");
            HttpClient _httpClient = new HttpClient() { BaseAddress = new Uri(_removeBackgroundSettings.EndPointBaseAddress2) };
            var response = await _httpClient.PostAsync(_removeBackgroundSettings.CropEndpoint, requestContent);

            if (dto.assignedId != null)
            {
                var stringCropResponse = await response.Content.ReadAsStringAsync();
                var cropResponse = JsonConvert.DeserializeObject<DatabaseFormCropImageDto>(stringCropResponse);
                var obj = _databaseFormImagesRepository.AsNoTracking().Where(w => w.Id == dto.assignedId).FirstOrDefault();
                if (obj != null)
                {
                    if (from?.ToUpper() == "REVIEW")
                    {
                        await UpdateImageReviewDatabaseForm(obj.DatabaseFormId);
                    }

                    obj.ImageLink = "/" + cropResponse.image.Replace("files", "EditedFiles");
                    await _databaseFormImagesRepository.UpdateAsync(obj);
                    await _unitOfWork.CommitAsync();
                }
                else
                    return await new Result().SetSuccessAsync("Assigned image is not found.");
            }
            return await new Result().SetSuccessAsync("Cropped successfully.");
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Resize the assigned image.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <param name="from"></param>
    /// <returns></returns>
    public async Task<Result> resizeAssginedImageAsync(
        ResizeAssignedImageDto dto,
        IHeaderDictionary header, string from)
    {
        try
        {
            if (from?.ToUpper() == "REVIEW")
            {
                await UpdateImageReviewDatabaseForm(dto.DatabaseFormId);
            }

            string reFileName = dto.ImageLink.Replace("EditedFiles", "files");
            string[] spArray = reFileName.Split("/");
            string fPath = spArray[spArray.Length - 3] + "/" + spArray[spArray.Length - 2];
            string fileNamewithoutExtension = Path.GetFileNameWithoutExtension(reFileName);
            string ext = await _awsStore.GetFileExtension(fPath, fileNamewithoutExtension, _awsSettings);

            if (ext != "")
            {
                var resizeImageObj = new
                {
                    url = Path.ChangeExtension(dto.ImageLink.Replace("EditedFiles", "files"), ext),
                    width = _removeBackgroundSettings.Width,
                    height = _removeBackgroundSettings.Height,
                    bucketName = _awsSettings.AwsBucketName
                };

                var resizeObj = Newtonsoft.Json.JsonConvert.SerializeObject(resizeImageObj);
                var requestContent = new StringContent(resizeObj, Encoding.UTF8, "application/json");


                string[] splitURL = dto.ImageLink.Split("/");
                string folderName = splitURL[splitURL.Length - 2];
                string fileName2 = splitURL[splitURL.Length - 1];

                var deleteFileName = Path.Combine("EditedFiles", folderName, fileName2);
                await _awsStore.DeleteImage(deleteFileName, _awsSettings);


                HttpClient _httpClient = new HttpClient() { BaseAddress = new Uri(_removeBackgroundSettings.EndPointBaseAddress2) };
                var response = await _httpClient.PostAsync(_removeBackgroundSettings.ResizeEndpoint, requestContent);
                if (!response.IsSuccessStatusCode)
                    return await new Result().SetErrorAsync(response.ReasonPhrase.ToString());
                else
                {
                    var stringCropResponse = await response.Content.ReadAsStringAsync();
                    var cropResponse = JsonConvert.DeserializeObject<DatabaseFormCropImageDto>(stringCropResponse);

                    var data = _databaseFormImagesRepository.AsNoTracking().Where(w => w.Id == dto.assignedImageId).FirstOrDefault();
                    if (data != null)
                    {
                        string[] cropSplitURL = cropResponse.image.Split("/");
                        string cropFileName = cropSplitURL[cropSplitURL.Length - 1];


                        data.ImageLink = "/" + cropResponse.image;
                        data.UpdatedAt = DateTime.Now;
                        data.ImageName = cropFileName;
                        await _databaseFormImagesRepository.UpdateAsync(data);
                        await _unitOfWork.CommitAsync();
                    }
                }
                return await new Result().SetSuccessAsync("Resized successfully.");
            }
            else
                return await new Result().SetSuccessAsync("File not found.");

        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Update the database form price.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> UpdateDatabaseFormPriceAsync(DatabaseFormPriceDto dto, IHeaderDictionary header)
    {
        try
        {
            var entity = await _databaseFormRepository
                .AsNoTracking()
                .FirstAsync(s => s.Id == dto.Id);

            if (entity != null)
            {
                entity.Price = dto.Price;
                entity.UpdatedAt = DateTime.Now;
                await _databaseFormRepository.UpdateAsync(entity);
                await _unitOfWork.CommitAsync();
                return await new Result().SetSuccessAsync("Database Form Price updated Successfully.");
            }
            else
            {
                return await new Result().SetErrorAsync("Database Form Not Found.");
            }
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Update the database form not working image.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> UpdateDatabaseFormNotWorkingImageAsync(
        DatabaseFormNotWorkingImageDto dto,
        IHeaderDictionary header)
    {
        var data = _databaseFormNotWorkingImagesRepository
            .AsNoTracking()
            .Where(w => w.EditedImageLink == dto.EditedImageLink)
            .FirstOrDefault();

        if (data != null)
        {
            data.IsWorking = true;
            await _databaseFormNotWorkingImagesRepository.UpdateAsync(data);
            await _unitOfWork.CommitAsync();
            return await new Result().SetSuccessAsync("Image is marked as proper edited.");
        }
        else
            return await new Result().SetErrorAsync("Image is not found");
    }

    /// <summary>
    /// Add a new image to the database form not working images.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> AddDatabaseFormNotWorkingImageAsync(
        DatabaseFormNotWorkingImageDto dto,
        IHeaderDictionary header)
    {
        try
        {
            var result = new Result();
            if (string.IsNullOrEmpty(dto.EditedImageLink))
                return await result.SetErrorAsync("Imagelink should not be blank");

            var data = _databaseFormNotWorkingImagesRepository
                .AsNoTracking()
                .Where(w => w.EditedImageLink == dto.EditedImageLink)
                .FirstOrDefault();

            if (data != null)
                return await result.SetErrorAsync("Image is already marked as not proper edited.");

            string editedImageKey = dto.EditedImageLink.TrimStart('/');
            string filePath = dto.EditedImageLink.Replace("EditedFiles", "files");
            string folderPath = filePath.Replace($"/{Path.GetFileName(filePath)}", string.Empty).TrimStart('/');
            string ext = await _awsStore.GetFileExtension(folderPath, Path.GetFileNameWithoutExtension(filePath), _awsSettings);


            using (var imageStream = AwsS3.GetS3ImageForInputStream(editedImageKey, _awsSettings))
            {
                if (imageStream == null)
                    return await result.SetErrorAsync("Could not retrieve the edited image from S3");

                // 2. Generate new key for not-working image folder
                string fileName = Path.GetFileName(editedImageKey);
                string notWorkingImageKey = $"notworking-images/{fileName}";

                // 3. Upload the image to not-working images folder
                imageStream.Position = 0; // Reset stream position
                await _awsStore.UploadImages(imageStream, notWorkingImageKey, _awsSettings);

                // 4. Create and save the database record with the new URL
                var entity = _mapper.Map<DatabaseFormNotWorkingImages>(dto);
                entity.EditedImageLink = $"/{notWorkingImageKey}";
                entity.ImageLink = Path.ChangeExtension(filePath, ext);
                entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
                entity.IsWorking = dto.IsWorking;
                entity.Notes = dto.Notes;
                await _databaseFormNotWorkingImagesRepository.AddAsync(entity);

                await _unitOfWork.CommitAsync();
                return await result.SetSuccessAsync("Image is marked as not proper edited.");
            }
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Get the list of not working images.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetNotWorkingImagesAsync(
        DatabaseFormNotWorkingImageFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new DatabaseFormNotWorkingImageFilterDto();

        var query = _databaseFormNotWorkingImagesRepository
            .AsNoTracking()
            .Select(s => new DatabaseFormNotWorkingImageListDto()
            {
                EditedImageLink = s.EditedImageLink,
                ImageLink = s.ImageLink,
                IsWorking = s.IsWorking,
                CreatedAt = s.CreatedAt,
                Notes = s.Notes,
                ImageName = s.ImageLink.Split("/", System.StringSplitOptions.None).Last()
            });

        query = new DatabaseFormNotWorkingImageListOrder(query, filter).OrderByQuery();
        var result = await new Result().SetPagingAsync(filter, query.Count());

        result.Data = query.ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Archive the database forms based on the provided IDs.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ArchiveAsync(IdsDtoWithFlag dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _databaseFormDeleteValidator.ValidateResultAsync(dto?.Ids);
        if (!result.Success) return result;

        foreach (var id in dto.Ids)
        {
            var entity = _databaseFormRepository
                .AsNoTracking()
                .FirstOrDefault(w => w.Id == id);

            if (entity != null)
            {
                entity.IsArchive = dto.IsArchive;
                entity.ArchiveDate = dto.IsArchive ? DateTime.UtcNow : null;
                await _databaseFormRepository.UpdateAsync(entity);
            }
        }

        await _unitOfWork.CommitAsync();
        ClearCache();

        return await new Result().SetSuccessAsync(Messages.RecordArchive, dto.Ids.Count);
    }

    /// <summary>
    /// Archive the database forms for a specific user and studio on a given date.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="isArchive"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ArchiveDatabaseFormsGroupListAsync(
        Guid userId,
        Guid studioId,
        string date,
        bool isArchive,
        IHeaderDictionary header)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var data = _databaseFormRepository
            .AsNoTracking()
            .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId && w.CreatedAt.Date == _date)
            .ToList();

        foreach (var item in data)
        {
            item.IsArchive = isArchive;
            item.ArchiveDate = isArchive ? DateTime.UtcNow : null;
            await _databaseFormRepository.UpdateAsync(item);
        }

        await _unitOfWork.CommitAsync();
        return await new Result().SetSuccessAsync("Group is archived successfully");
    }

    /// <summary>
    /// Calculate the review progress bar percentage for a specific user and studio on a given date.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ReviewProgressbar(Guid userId, Guid studioId, string date, IHeaderDictionary header)
    {
        try
        {
            DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

            var fromDetail = _databaseFormRepository
                .AsNoTracking()
                .Include(i => i.StudioForm)
                .Where(w => w.UserId == userId && w.StudioForm.StudioId == studioId
                    && w.CreatedAt.Date == _date)
                .Select(s => new
                {
                    studioId = s.StudioForm.StudioId,
                    CreatedDate = s.StudioForm.CreatedAt.ToString("dd-MM-yyyy"),
                    IsReview = s.IsReview
                })
                .ToList();

            int reviewCount = fromDetail.Count(c => c.IsReview);
            int totalCount = fromDetail.Count;
            var percentage = Math.Round((decimal)(100 * reviewCount) / totalCount, 2);

            var result = await new Result().SetSuccessAsync();
            result.Data = percentage;
            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Update the SKU reference for a database form image.
    /// </summary>
    /// <param name="databaseFormImageId"></param>
    /// <param name="isSkuReference"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> UpdateImageSkuReference(
        Guid databaseImageId,
        bool isSkuReference,
        IHeaderDictionary header)
    {
        try
        {

            var data = _databaseFormImagesRepository
                .AsNoTracking()
                .Where(w => w.Id == databaseImageId)
                .FirstOrDefault();

            if (data != null)
            {
                data.IsSKUReference = isSkuReference;
                data.UpdatedAt = DateTime.Now;
                await _databaseFormImagesRepository.UpdateAsync(data);
                await _unitOfWork.CommitAsync();
            }

            return await new Result().SetSuccessAsync("Database form image sku reference updated");
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Remove background images from the database.
    /// </summary>
    /// <param name="assignedId"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public async Task<Result> RemoveBackGroundImagesByFileName(Guid assignedId, string fileName)
    {
        try
        {
            // Get the database form image to determine the folder
            var databaseFormImage = _databaseFormImagesRepository
                .AsNoTracking()
                .Include(i => i.DatabaseForm)
                .Include(i => i.DatabaseForm.StudioForm)
                .Include(i => i.DatabaseForm.StudioForm.Studio)
                .Where(w => w.Id == assignedId)
                .FirstOrDefault();

            if (databaseFormImage == null)
            {
                return await new Result().SetErrorAsync("Database form image not found");
            }

            // Get folder name from the database form
            string studioName = databaseFormImage.DatabaseForm.StudioForm.Studio.BrandName;
            string createdDate = databaseFormImage.DatabaseForm.StudioForm.CreatedAt.ToString("dd-MM-yyyy");
            string folderName = studioName + "_" + createdDate;

            // Count existing processed images in the folder to determine API version
            string editableDirectoryName = "EditedFiles/" + folderName;
            var editableImages = _awsStore.GetFiles(editableDirectoryName, _awsSettings).Select(s => s.Key.Replace("files/", "").Replace("EditedFiles/", "")).ToList();
            int processedImageCount = editableImages?.Count ?? 0;

            // Determine API version based on processed image count for this folder
            string backgroundImageApiVersion = "v4";
            var resizeImageObj = new
            {
                url = _awsSettings.CloudfrontImageUrl + fileName,
                width = _removeBackgroundSettings.Width,
                height = _removeBackgroundSettings.Height,
                bucketName = _awsSettings.AwsBucketName,
                extension = _removeBackgroundSettings.Extension
            };

            var resizeObj = Newtonsoft.Json.JsonConvert.SerializeObject(resizeImageObj);
            var requestContent = new StringContent(resizeObj, Encoding.UTF8, "application/json");
            HttpClient _httpClient = new HttpClient() { BaseAddress = new Uri(_removeBackgroundSettings.EndPointBaseAddress1) };
            var endpoint = await GetBackgroundRemoveEndpoint(backgroundImageApiVersion);
            var response = await _httpClient.PostAsync(endpoint, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var obj = _databaseFormImagesRepository
                    .AsNoTracking()
                    .Where(w => w.Id == assignedId)
                    .FirstOrDefault();

                if (obj != null)
                {
                    obj.ImageLink = fileName.Replace("files", "EditedFiles").Replace("jpg", "jpeg").Replace("JPG", "jpeg");
                    await _databaseFormImagesRepository.UpdateAsync(obj);
                    await _unitOfWork.CommitAsync();
                }

                return await new Result().SetSuccessAsync("Removed background successfully.");
            }
            else
                return await new Result().SetErrorAsync("Error in remove background");
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Archive multiple database forms group list.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> MultipleArchiveDatabaseFormsGroupListAsync(MultipleActionPerformDto dto, IHeaderDictionary header)
    {
        var recordtoUpdate = new List<DatabaseForm>();

        for (int i = 0; i < dto.userIds.Length; i++)
        {
            var data = _databaseFormRepository
                .AsNoTracking()
                .Where(w => w.UserId == dto.userIds[i] && w.StudioForm.StudioId == dto.studioIds[i] && w.CreatedAt.Date == dto.dates[i] && !w.IsDelete)
                .ToList();

            recordtoUpdate.AddRange(data);
        }
        
        recordtoUpdate = recordtoUpdate
            .GroupBy(x => x.Id)
            .Select(g => g.First())
            .ToList();

        recordtoUpdate.ForEach(item =>
        {
            item.ArchiveDate = dto.isArchive ? DateTime.UtcNow : null;
            item.IsArchive = dto.isArchive;
        });

        await _databaseFormRepository.UpdateListAsync(recordtoUpdate);
        await _unitOfWork.CommitAsync();

        return await new Result().SetSuccessAsync("Group is archived successfully");
    }

    /// <summary>
    /// Delete multiple database forms group list.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> MultipleDeleteDatabaseFormsGroupListAsync(
        MultipleActionPerformDto dto,
        IHeaderDictionary header)
    {
        var recordtoUpdate = new List<DatabaseForm>();

        for (int i = 0; i < dto.userIds.Length; i++)
        {
            var data = _databaseFormRepository
                .AsNoTracking()
                .Where(w => w.UserId == dto.userIds[i] && w.StudioForm.StudioId == dto.studioIds[i] && w.CreatedAt.Date == dto.dates[i] && !w.IsDelete)
                .ToList();

            recordtoUpdate.AddRange(data);
        }
        
        recordtoUpdate = recordtoUpdate
            .GroupBy(x => x.Id)
            .Select(g => g.First())
            .ToList();

        recordtoUpdate.ForEach(item =>
        {
            item.IsDelete = true;
        });

        await _databaseFormRepository.UpdateListAsync(recordtoUpdate);
        await _unitOfWork.CommitAsync();

        return await new Result().SetSuccessAsync("Group is deleted successfully");
    }

    /// <summary>
    /// Delete multiple images from the database.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> MultipleDeleteImagesAsync(
        MultipleActionPerformDto dto,
        IHeaderDictionary header)
    {
        string errormessage = string.Empty;

        if (dto.studioIds.Length == 0 || dto.userIds.Length == 0)
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);

        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var mappedUsers = await _adminUserService.GetMappedUsersAsync(loggedInUserId);

        var query = _databaseFormRepository
            .AsNoTracking()
            .Include(i => i.StudioForm)
            .Include(i => i.DatabaseFormImages)
            .Include(i => i.StudioForm.Studio)
            .Where(w => (isAdministrator || mappedUsers.Contains(w.CreatedById)) && !w.IsDelete)
            .AsQueryable();

        for (int i = 0; i < dto.userIds.Length; i++)
        {
            var studio = await _lookUpRepository.AsNoTracking().FirstOrDefaultAsync(s => s.Id == dto.studioIds[i]);

            DatabaseFormFilterDto filter = new DatabaseFormFilterDto();
            filter.StudioId = dto.studioIds[i];
            filter.UserId = dto.userIds[i];
            filter.Date = dto.dates[i];

            query = new DatabaseFormFilter(query, filter).FilteredQuery();
            var databaseForms = query.ToList();
            IdsDto dtoIds = new IdsDto();
            foreach (var databaseform in databaseForms)
            {
                var ids = databaseform.DatabaseFormImages.Select(x => x.Id).ToList();
                if (ids.Count > 0)
                    dtoIds.Ids.AddRange(ids);

                if (databaseform.IsAutoAssignedImages)
                {
                    DatabaseForm databaseFormResult = _databaseFormRepository
                        .AsNoTracking()
                        .Where(w => w.Id == databaseform.Id)
                        .FirstOrDefault();

                    if (databaseFormResult != null)
                    {
                        databaseFormResult.IsAutoAssignedImages = false;
                        await _databaseFormRepository.UpdateAsync(databaseFormResult);
                    }
                }
            }

            if (dtoIds.Ids.Count != 0)
                await DeleteImages(dtoIds);
            else
                errormessage += "Images not found for studio : " + studio.BrandName + " and date : " + Convert.ToDateTime(filter.Date).ToString("dd-MM-yyyy") + ".\n";
        }

        if (errormessage != null && errormessage != string.Empty)
        {
            return await new Result().SetErrorAsync(errormessage);
        }
        else
        {
            return await new Result().SetSuccessAsync(Messages.RecordDelete);
        }
    }

    /// <summary>
    /// Get the previous and next database forms based on the ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetPreviousNextDatabaseFormsBasedOnId(
        Guid id,
        IHeaderDictionary header)
    {
        var filter = new DatabaseFormFilterDto();
        var databaseFormRecord = await ByIdAsync(id);
        var databaseFormData = databaseFormRecord?.Data;

        if (databaseFormData != null)
        {
            filter.UserId = databaseFormData.UserId;
            var studioFormId = (Guid)databaseFormData.StudioFormId;

            filter.StudioId = _studioFormRepository
                .AsNoTracking()
                .Where(x => x.Id == studioFormId)
                .Select(x => x.StudioId)
                .FirstOrDefault();

            filter.Date = databaseFormData.CreatedAt.Date;
        }

        var query = _databaseFormRepository
            .AsNoTracking()
            .Where(w => !w.IsDelete).AsQueryable();

        query = new DatabaseFormFilter(query, filter).FilteredQuery();
        query = new DatabaseFormListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => s.Id).ToList();

        var result = await new Result().SetSuccessAsync();

        result.Data = data;

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get the thumbnail images file names.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> GetThumbnailImagesFileName(Guid id)
    {
        string folderName = GetFolderName(id);
        string directoryName = "thumbFiles/" + folderName;

        var thumbFilesImages = _awsStore
            .GetFiles(directoryName, _awsSettings)
            .Select(s => Path.GetFileName(s.Key))
            .ToList();

        var result = await new Result().SetSuccessAsync();
        result.Data = thumbFilesImages;
        return result;
    }

    /// <summary>
    /// Get the database form by SKU.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    public async Task<Result> GetDatabaseFormUserIdStudioIdAndDateBySkuAsync(
        string sku)
    {
        var databaseForm = await _databaseFormRepository
            .AsNoTracking()
            .Include(x => x.StudioForm)
            .FirstOrDefaultAsync(x => x.SKU.ToLower() == sku.ToLower() && !x.IsDelete);

        var databaseFormDto = _mapper.Map<GetDatabaseFormUserIdStudioIdAndDateDto>(databaseForm);

        var result = await new Result()
            .SetDataAsync(databaseFormDto);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get the database form ID by SKU.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    public async Task<Result> GetDatabaseFormIdBySkuAsync(
        string sku)
    {
        var databaseForm = await _databaseFormRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SKU.ToLower() == sku.ToLower() && !x.IsDelete);

        var databaseFormDto = _mapper.Map<GetDatabaseFormIdDto>(databaseForm);

        var result = await new Result()
            .SetDataAsync(databaseFormDto);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get the database form ID by Aistetic Id.
    /// </summary>
    /// <param name="aisteticId"></param>
    /// <returns></returns>
    public async Task<Result> GetDatabaseFormIdByAisteticIdAsync(
        string aisteticId)
    {
        var aisteticData = await _aisteticDataRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AisteticId.ToLower() == aisteticId.ToLower());

        var databaseFormDto = new GetDatabaseFormIdDto
        {
            Id = aisteticData.DatabaseFormId,
        };

        var result = await new Result()
            .SetDataAsync(databaseFormDto);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Removes all AI data from the database forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> RemoveAllAiData(
        DatabaseFormFilterDto dto,
        IHeaderDictionary header)
    {
        try
        {
            var filter = dto ?? new DatabaseFormFilterDto();

            var query = _databaseFormRepository
                .AsNoTracking()
                .Include(i => i.StudioForm)
                .Include(i => i.StudioForm.Studio)
                .Where(w => !w.IsDelete && w.IsArchive == dto.IsArchive)
                .AsQueryable();

            query = new DatabaseFormFilter(query, filter).FilteredQuery();
            query = new DatabaseFormListOrder(query, filter).OrderByQuery();

            var databaseForms = await query
                .Where(form => form.IsBrandIdAIData || form.IsGenderIdAIData || form.IsCategoryIdAIData || form.IsEbayCategoryIdAIData
                    || form.IsItemTypeIdAIData || form.IsStyleIdAIData || form.IsColourIdAIData || form.IsModelIdAIData
                    || form.IsPatternIdAIData || form.IsMaterialIdAIData || form.IsClourserIdAIData || form.IsFitIdAIData
                    || form.IsFabricTypeIdAIData || form.IsNecklineIdAIData)
                .ToListAsync();

            foreach (var form in databaseForms)
            {
                form.BrandId = form.IsBrandIdAIData ? null : form.BrandId;
                form.IsBrandIdAIData = false;

                form.GenderId = form.IsGenderIdAIData ? null : form.GenderId;
                form.IsGenderIdAIData = false;

                form.CategoryId = form.IsCategoryIdAIData ? null : form.CategoryId;
                form.IsCategoryIdAIData = false;

                form.EbayCategoryId = form.IsEbayCategoryIdAIData ? null : form.EbayCategoryId;
                form.IsEbayCategoryIdAIData = false;

                form.ItemTypeId = form.IsItemTypeIdAIData ? null : form.ItemTypeId;
                form.IsItemTypeIdAIData = false;

                form.StyleId = form.IsStyleIdAIData ? null : form.StyleId;
                form.IsStyleIdAIData = false;

                form.ColourId = form.IsColourIdAIData ? null : form.ColourId;
                form.IsColourIdAIData = false;

                form.ModelId = form.IsModelIdAIData ? null : form.ModelId;
                form.IsModelIdAIData = false;

                form.PatternId = form.IsPatternIdAIData ? null : form.PatternId;
                form.IsPatternIdAIData = false;

                form.MaterialId = form.IsMaterialIdAIData ? null : form.MaterialId;
                form.IsMaterialIdAIData = false;

                form.ClouserId = form.IsClourserIdAIData ? null : form.ClouserId;
                form.IsClourserIdAIData = false;

                form.FitId = form.IsFitIdAIData ? null : form.FitId;
                form.IsFitIdAIData = false;

                form.FabricTypeId = form.IsFabricTypeIdAIData ? null : form.FabricTypeId;
                form.IsFabricTypeIdAIData = false;

                form.NecklineId = form.IsNecklineIdAIData ? null : form.NecklineId;
                form.IsNecklineIdAIData = false;

                // Get and update category options
                var categoryOptions = await _databaseFormCategoryOptionDetailRepository
                    .AsNoTracking()
                    .Where(x => x.DatabaseFormId == form.Id && x.IsAIData)
                    .ToListAsync();

                foreach (var option in categoryOptions)
                {
                    option.CategoryOptionValue = null;
                    option.IsAIData = false;
                    await _databaseFormCategoryOptionDetailRepository.UpdateAsync(option);
                }

                await _databaseFormRepository.UpdateAsync(form);

                // Remove related AIstetic data
                var aisteticData = await _aisteticDataRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DatabaseFormId == form.Id);

                if (aisteticData != null)
                {
                    await _aisteticDataRepository.DeleteAsync(aisteticData.Id);
                }
            }

            await _unitOfWork.CommitAsync();
            ClearCache();

            return await new Result().SetSuccessAsync("AI data removed successfully");
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync($"Error removing AI data: {ex.Message}");
        }
    }

    private async Task<string> GetBackgroundRemoveApiVersion()
    {
        var generalSetting = await _generalSettingsRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Key == "BACKGROUND_IMAGE_API_VERSION");

        return generalSetting?.Value ?? "v2"; // Default to v2 if not set
    }

    private async Task<string> GetBackgroundRemoveEndpoint(string apiVersion)
    {
        return $"/api/image/upload-url-{apiVersion}";
    }

    /// <summary>
    /// Process annotated image from AisteticData and store in S3 and database
    /// </summary>
    /// <param name="databaseFormId">The database form ID to process annotated image for</param>
    /// <returns>Result indicating success or failure</returns>
    public async Task<Result> ProcessAnnotatedImage(Guid databaseFormId)
    {
        try
        {
            // Get AisteticData for the database form
            var aisteticData = await _aisteticDataRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.DatabaseFormId == databaseFormId);

            if (aisteticData == null || string.IsNullOrEmpty(aisteticData.AnnotatedImg))
            {
                return await new Result().SetErrorAsync("No annotated image found for this database form");
            }

            // Check if annotated image already exists in database
            bool annotatedImageExists = await _databaseFormImagesRepository
                .AsNoTracking()
                .AnyAsync(m => m.DatabaseFormId == databaseFormId &&
                              m.DatabaseFormImagesType == DatabaseFormImagesType.AnnonatedImages);

            if (annotatedImageExists)
            {
                return await new Result().SetErrorAsync("Annotated image already exists for this database form");
            }

            // Get the first assigned image to use its path
            var firstAssignedImage = await _databaseFormImagesRepository
            .AsNoTracking()
            .Where(x => x.DatabaseFormId == databaseFormId)
            .OrderBy(x => x.ImageName)
            .FirstOrDefaultAsync();

            if (firstAssignedImage == null)
            {
                return await new Result().SetErrorAsync("No assigned image for this database form");
            }

            var originalPath = firstAssignedImage.ImageLink;
            var directory = Path.GetDirectoryName(originalPath).Replace("\\", "/");
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalPath);
            var extension = Path.GetExtension(originalPath);
            var newFileName = $"{fileNameWithoutExt}-annotated_image{extension}";
            var newPath = $"{directory}/{newFileName}";


            // Download and store image in S3
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                try
                {
                    var imageBytes = await httpClient.GetByteArrayAsync(aisteticData.AnnotatedImg);
                    // Upload to S3
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        ms.Position = 0;
                        await this._awsStore.UploadImages(ms, newPath.TrimStart("/"), _awsSettings);
                    }

                    // Create new database form image entry
                    var newImage = new DatabaseFormImages
                    {
                        DatabaseFormId = databaseFormId,
                        ImageName = newFileName,
                        ImageLink = newPath,
                        DatabaseFormImagesType = DatabaseFormImagesType.AnnonatedImages,
                        CreatedById = firstAssignedImage.CreatedById,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _databaseFormImagesRepository.AddAsync(newImage);
                    await _unitOfWork.CommitAsync();
                    _memoryCache?.Remove($"Images_{databaseFormId}");
                    return await new Result().SetSuccessAsync("Annotated image processed successfully");
                }
                catch (Exception ex)
                {
                    var systemErrorLog = new SystemLog()
                    {
                        ModuleName = "ProcessAnnotatedImage",
                        RequestHeader = $"DatabaseFormId: {databaseFormId}",
                        RequestJson = "",
                        ResponseJson = ex.Message,
                        Status = "Error",
                        IsError = true
                    };

                    _systemLogService.Create(systemErrorLog);
                    return await new Result().SetErrorAsync($"Failed to process annotated image: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "ProcessAnnotatedImage",
                RequestHeader = $"DatabaseFormId: {databaseFormId}",
                RequestJson = "",
                ResponseJson = ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);
            return await new Result().SetErrorAsync($"Failed to process annotated image: {ex.Message}");
        }
    }
}
