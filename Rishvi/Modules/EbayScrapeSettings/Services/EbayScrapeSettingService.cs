using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.EbayScrapeSettings.CacheManagers;
using Rishvi.Modules.EbayScrapeSettings.Filters;
using Rishvi.Modules.EbayScrapeSettings.ListOrders;
using Rishvi.Modules.EbayScrapeSettings.Models;
using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;
using Rishvi.Modules.EbayScrapeSettings.Validators;

using System.Data.Common;

namespace Rishvi.Modules.EbayScrapeSettings.Services;

/// <summary>
/// Service responsible for managing EbayScrapeSetting
/// </summary>
public class EbayScrapeSettingAdminService : IEbayScrapeSettingAdminService
{
    private readonly IRepository<EbayScrapeSetting> _EbayScrapeSettingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly EbayScrapeSettingCreateValidator _EbayScrapeSettingCreateValidator;
    private readonly EbayScrapeSettingEditValidator _EbayScrapeSettingEditValidator;
    private readonly EbayScrapeSettingDeleteValidator _EbayScrapeSettingDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private SqlContext _context { get; }
    private readonly IHttpClientFactory _httpClientFactory;

    public EbayScrapeSettingAdminService(
        IRepository<EbayScrapeSetting> EbayScrapeSettingRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        EbayScrapeSettingCreateValidator EbayScrapeSettingCreateValidator,
        EbayScrapeSettingEditValidator EbayScrapeSettingEditValidator,
        EbayScrapeSettingDeleteValidator EbayScrapeSettingDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        IHttpClientFactory httpClientFactory)
    {
        _EbayScrapeSettingRepository = EbayScrapeSettingRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _EbayScrapeSettingCreateValidator = EbayScrapeSettingCreateValidator;
        _EbayScrapeSettingEditValidator = EbayScrapeSettingEditValidator;
        _EbayScrapeSettingDeleteValidator = EbayScrapeSettingDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Get list of EbayScrapeSetting
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(EbayScrapeSettingFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new EbayScrapeSettingFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _EbayScrapeSettingRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new EbayScrapeSettingListDto
            {
                Id = t.Id,
                ProductSearchText = t.ProductSearchText,
                NoOfRecordsSave = t.NoOfRecordsSave,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new EbayScrapeSettingFilter(query, filter)
            .FilteredQuery();

        query = new EbayScrapeSettingListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create EbayScrapeSetting
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(EbayScrapeSettingCreateDto dto, IHeaderDictionary header)
    {
        var result = await _EbayScrapeSettingCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var httpClient = _httpClientFactory
            .CreateClient("EbayScrapeHttpClient");

        var content = new MultipartFormDataContent
        {
            { new StringContent(dto.ProductSearchText), "query" },
            { new StringContent(dto.NoOfRecordsSave.ToString()), "number_of_items" },
            { new StringContent("true"), "isActive" }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/ebay/search_query/create");
        request.Content = content;

        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var responsestring = await response.Content.ReadAsStringAsync();
        JObject responseObject = JObject.Parse(responsestring);

        var entity = _mapper.Map<EbayScrapeSetting>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        entity.ScrappingSystemId = Convert.ToInt32(responseObject["id"]);

        await _EbayScrapeSettingRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit EbayScrapeSetting
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(EbayScrapeSettingEditDto dto)
    {
        dto ??= new EbayScrapeSettingEditDto();

        var result = await _EbayScrapeSettingEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _EbayScrapeSettingRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        var httpClient = _httpClientFactory
            .CreateClient("EbayScrapeHttpClient");

        var content = new MultipartFormDataContent
        {
            { new StringContent(dto.ProductSearchText), "query" },
            { new StringContent(dto.NoOfRecordsSave.ToString()), "number_of_items" },
        };

        var request = new HttpRequestMessage(HttpMethod.Put, $"/api/ebay/search_query/update/{entity.ScrappingSystemId?.ToString()}");
        request.Content = content;

        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _EbayScrapeSettingRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Delete EbayScrapeSetting
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        try
        {
            if (dto == null || dto.Ids.Count == 0)
            {
                return await new Result()
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            var result = await _EbayScrapeSettingDeleteValidator
                .ValidateResultAsync(dto?.Ids);

            if (!result.Success)
                return result;

            foreach (var id in dto.Ids)
            {
                var entity = await _EbayScrapeSettingRepository
                    .AsNoTracking()
                    .FirstAsync(s => s.Id == id);

                var httpClient = _httpClientFactory.CreateClient("EbayScrapeHttpClient");
                var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/ebay/search_query/delete/{entity.ScrappingSystemId?.ToString()}");
                var response = await httpClient.SendAsync(request);

                response.EnsureSuccessStatusCode();
                await _EbayScrapeSettingRepository.DeleteAsync(id);
            }

            await _unitOfWork.CommitAsync();

            ClearCache();

            return await new Result()
                .SetData(true)
                .SetSuccessAsync("Total " + dto.Ids.Count + " record(s) has been deleted.");
        }
        catch (Exception ex)
        {
            return await new Result().SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Get EbayScrapeSetting by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var EbayScrapeSettingEditDto = new EbayScrapeSettingEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(EbayScrapeSettingEditDto);
        }

        var entity = await _EbayScrapeSettingRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        EbayScrapeSettingEditDto = _mapper.Map<EbayScrapeSettingEditDto>(entity);

        return await new Result()
            .SetDataAsync(EbayScrapeSettingEditDto);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        EbayScrapeSettingCacheManager.ClearCache();
    }

    /// <summary>
    /// Import EbayScrapeSetting
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportEbayScrapeSettingAsync(List<EbayScrapeSettingImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var EbayScrapeSettingList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertEbayScrapeSetting")
                .WithSqlParam("json", JsonConvert.SerializeObject(EbayScrapeSettingList));

            var insertresult = await DbHelper
                .ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                return await new Result()
                    .SetErrorAsync(insertresult[0].ErrorMessage);
            }
            await UpdateSystemId();

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync("Data has been imported successfully.");
    }

    /// <summary>
    /// Update System Id
    /// </summary>
    /// <returns></returns>
    public async Task<Result> UpdateSystemId()
    {
        var query = _EbayScrapeSettingRepository
            .AsNoTracking()
            .Where(w => w.ScrappingSystemId == null)
            .Select(t => new EbayScrapeSettingListDto
            {
                Id = t.Id,
                ProductSearchText = t.ProductSearchText,
                NoOfRecordsSave = t.NoOfRecordsSave,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        var pendingList = query.ToList();

        foreach (var item in pendingList)
        {
            var httpClient = _httpClientFactory
                .CreateClient("EbayScrapeHttpClient");

            var content = new MultipartFormDataContent
            {
                { new StringContent(item.ProductSearchText), "query" },
                { new StringContent(item.NoOfRecordsSave.ToString()), "number_of_items" },
                { new StringContent("true"), "isActive" }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/ebay/search_query/create");
            request.Content = content;
            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var responsestring = await response.Content.ReadAsStringAsync();
            JObject responseObject = JObject.Parse(responsestring);

            var entity = await _EbayScrapeSettingRepository
                .AsNoTracking()
                .FirstAsync(s => s.Id == item.Id);

            entity.ScrappingSystemId = Convert.ToInt32(responseObject["id"]);
            await _EbayScrapeSettingRepository.UpdateAsync(entity);
        }
        await _unitOfWork.CommitAsync();

        return await new Result()
            .SetSuccessAsync("Data has been successfully updated.");
    }

    /// <summary>
    /// Update Existing Record System Id
    /// </summary>
    /// <returns></returns>
    public async Task<Result> UpdateExistingRecordSystemId()
    {
        var query = _EbayScrapeSettingRepository
            .AsNoTracking()
            .Where(w => w.ScrappingSystemId == null);

        var pendingList = query.ToList();

        JObject responseObject = null;
        int page = 1;

        do
        {
            var httpClient = _httpClientFactory
                .CreateClient("EbayScrapeHttpClient");

            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/ebay/search_queries?page={page}");
            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var responsestring = await response.Content.ReadAsStringAsync();
            responseObject = JObject.Parse(responsestring);
            JArray data = responseObject["results"] as JArray;

            page++;

            foreach (var item in data)
            {
                var entity = pendingList
                    .FirstOrDefault(s => s.ProductSearchText == item["query"].ToString());

                if (entity != null)
                {
                    entity.ScrappingSystemId = Convert.ToInt32(item["id"]);
                    await _EbayScrapeSettingRepository.UpdateAsync(entity);
                }
            }

            await _unitOfWork.CommitAsync();

        } while (responseObject["next"] != null);

        return await new Result()
            .SetSuccessAsync("Data has been successfully updated.");
    }

    /// <summary>
    /// Scrape Overview
    /// </summary>
    /// <returns></returns>
    public async Task<Result> ScrapeOverview()
    {
        var httpClient = _httpClientFactory
            .CreateClient("EbayScrapeHttpClient");

        var response = await httpClient.GetAsync("/api/ebay/scrape_overview");
        

        if (response.StatusCode == HttpStatusCode.OK)
        {
            response.EnsureSuccessStatusCode();
            var responsestring = await response.Content.ReadAsStringAsync();
            var scrapeOverviewDto = JsonConvert.DeserializeObject<ScrapeOverviewDto>(responsestring);

            return await new Result()
                .SetDataAsync(scrapeOverviewDto);
        }
        return await new Result()
            .SetErrorAsync("Data not found.");

    }

    /// <summary>
    /// Ebay Scrape Data List
    /// </summary>
    /// <param name="ebayScrapeListFilterDto"></param>
    /// <returns></returns>
    public async Task<Result> EbayScrapeDataList(EbayScrapeListFilterDto ebayScrapeListFilterDto)
    {
        var httpClient = _httpClientFactory
            .CreateClient("EbayScrapeHttpClient");

        string url = string.Format("/api/ebay/list?start_date={0}&end_date={1}&page={2}&page_size={3}"
                                    , ebayScrapeListFilterDto.StartDate == null ? "" : ebayScrapeListFilterDto.StartDate.Value.ToString("yyyy-MM-dd")
                                    , ebayScrapeListFilterDto.EndDate == null ? "" : ebayScrapeListFilterDto.EndDate.Value.ToString("yyyy-MM-dd")
                                    , ebayScrapeListFilterDto.Page
                                    , ebayScrapeListFilterDto.Size);

        var response = await httpClient.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            response.EnsureSuccessStatusCode();
            var responsestring = await response.Content.ReadAsStringAsync();
            EbayScrapeDto ebayScrapeDto = JsonConvert.DeserializeObject<EbayScrapeDto>(responsestring);

            return await new Result()
                .SetDataAsync(ebayScrapeDto);
        }
        return await new Result()
            .SetErrorAsync("Data not found.");
    }
}
