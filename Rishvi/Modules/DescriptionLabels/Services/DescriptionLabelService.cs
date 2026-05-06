using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DescriptionLabels.CacheManagers;
using Rishvi.Modules.DescriptionLabels.Filters;
using Rishvi.Modules.DescriptionLabels.ListOrders;
using Rishvi.Modules.DescriptionLabels.Models;
using Rishvi.Modules.DescriptionLabels.Models.DTOs;
using Rishvi.Modules.DescriptionLabels.Validators;

using System.Data.Common;

using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.Core.Content;
using System;
using System.Threading.Tasks;

namespace Rishvi.Modules.DescriptionLabels.Services;

/// <summary>
/// Service for handling description label.
/// </summary>
public class DescriptionLabelAdminService : IDescriptionLabelAdminService
{
    private readonly IRepository<DescriptionLabel> _descriptionLabelRepository;
    private readonly IRepository<Size> _sizeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly DescriptionLabelCreateValidator _descriptionLabelCreateValidator;
    private readonly DescriptionLabelEditValidator _descriptionLabelEditValidator;
    private readonly DescriptionLabelDeleteValidator _descriptionLabelDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly SqlContext _context;
    private readonly ILogger<DescriptionLabelAdminService> _logger;
    private readonly IdsDtoValidator _idsDtoValidator;

    public DescriptionLabelAdminService(
        IRepository<DescriptionLabel> descriptionLabelRepository,
        IRepository<Size> sizeRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        DescriptionLabelCreateValidator descriptionLabelCreateValidator,
        DescriptionLabelEditValidator descriptionLabelEditValidator,
        DescriptionLabelDeleteValidator descriptionLabelDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        ILogger<DescriptionLabelAdminService> logger,
        IdsDtoValidator idsDtoValidator)
    {
        _descriptionLabelRepository = descriptionLabelRepository;
        _sizeRepository = sizeRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _descriptionLabelCreateValidator = descriptionLabelCreateValidator;
        _descriptionLabelEditValidator = descriptionLabelEditValidator;
        _descriptionLabelDeleteValidator = descriptionLabelDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _logger = logger;
        _idsDtoValidator = idsDtoValidator;
    }

    /// <summary>
    /// List description label.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(DescriptionLabelFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new DescriptionLabelFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        var isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _descriptionLabelRepository
            .AsNoTracking()
            .Include(x => x.Size)
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new DescriptionLabelListDto
            {
                Id = t.Id,
                DescriptionLabelName = t.DescriptionLabelName,
                Size = t.Size.SizeName,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt
            });

        query = new DescriptionLabelFilter(query, filter).FilteredQuery();
        query = new DescriptionLabelListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return result;
    }

    /// <summary>
    /// Create description label.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(DescriptionLabelCreateDto dto, IHeaderDictionary header)
    {
        var result = await _descriptionLabelCreateValidator.ValidateResultAsync(dto);
        
        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for creating DescriptionLabel with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
        }
        
        var size = await _sizeRepository.GetByIdAsync(dto.SizeId);

        if (size is null && dto.SizeId.HasValue)
        {
            _logger.LogWarning(
                "Invalid Size detected. dto.SizeId = {SizeId}, dto = {@Dto}", 
                dto.SizeId, dto);

            return await new Result()
                .SetErrorAsync(Messages.DescriptionLabels_Size_Invalid); 
        }

        var entity = _mapper.Map<DescriptionLabel>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        entity.Size = size;

        await _descriptionLabelRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.DescriptionLabels_Create_Success);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit description label.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(DescriptionLabelEditDto dto)
    {
        dto ??= new DescriptionLabelEditDto();

        var result = await _descriptionLabelEditValidator.ValidateResultAsync(dto);
        
        if (!result.Success)
        {
            _logger.LogWarning("Validation failed for editing DescriptionLabel with {Message}, and Errors: {Errors}",
                result.Message, result.Errors);

            return result;
            
        }

        var entity = await _descriptionLabelRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);
        
        var size = await _sizeRepository.GetByIdAsync(dto.SizeId);
        
        if (size is null && dto.SizeId.HasValue)
        {
            _logger.LogWarning(
                "Invalid Size detected. dto.SizeId = {SizeId}, dto = {@Dto}", 
                dto.SizeId, dto);

            return await new Result()
                .SetErrorAsync(Messages.DescriptionLabels_Size_Invalid); 
        }

        _mapper.Map(dto, entity);
        entity.IsActive = true;
        entity.Size = size;

        await _descriptionLabelRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.DescriptionLabels_Edit_Success);

        return result;
    }

    /// <summary>
    /// Delete description label.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        var result = await _idsDtoValidator.ValidateResultAsync(dto);
        if (!result.Success)
        {
            _logger.LogWarning(
                "Validation failed for deleting DescriptionLabels with Ids: {Ids}, Message: {Message}, Errors: {Errors}",
                dto.Ids, result.Message, result.Errors);

            return result;
        }


        foreach (var id in dto.Ids)
        {
            await _descriptionLabelRepository.DeleteAsync(id);
        }


        await _unitOfWork.CommitAsync();


        ClearCache();

        var successMessage = string.Format(Messages.Common_Delete_Success, dto.Ids.Count);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync(successMessage);
    }



    /// <summary>
    /// Get description label by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _descriptionLabelRepository
            .AsNoTracking()
            .Include(w => w.Size)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            _logger.LogWarning("DescriptionLabel with ID {Id} not found", id);

            return await new Result()
                .SetErrorAsync(Messages.DescriptionLabels_Get_NotFound);
        }

        var descriptionLabelEditDto = _mapper.Map<DescriptionLabelEditDto>(entity);

        return await new Result()
            .SetDataAsync(descriptionLabelEditDto);
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        DescriptionLabelCacheManager.ClearCache();
    }

    /// <summary>
    /// Import description label.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportDescriptionLabelAsync(List<DescriptionLabelImportCreateDto> dto)
    {
        for (var i = 0; i < dto.Count;)
        {
            var descriptionLabelList = dto.Skip(i).Take(2000).ToList();

            var cmd = _context
                .LoadStoredProc("sp_InsertDescriptionLabel")
                .WithSqlParam("json", JsonConvert.SerializeObject(descriptionLabelList));

            var insertResult = await DbHelper.ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertResult != null && insertResult.Count > 0)
            {
                _logger.LogWarning("Insert operation failed: {Error}", insertResult[0].ErrorMessage);
                
                return await new Result()
                    .SetErrorAsync(insertResult[0].ErrorMessage);
            }

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync(Messages.DescriptionLabels_Import_Success);
    }

    /// <summary>
    /// Search description label.
    /// </summary>
    /// <param name="search"></param>
    /// <returns></returns>
    public async Task<Result> SearchAsync(string search)
    {
        if (!string.IsNullOrEmpty(search) && search.Length >= 2)
        {
            _logger.LogInformation("Searching Notes with term: {Search}", search);
            var descriptionLabel = _descriptionLabelRepository
                .AsNoTracking()
                .Include(w => w.Size)
                .Where(w => w.DescriptionLabelName.Contains(search))
                .Select(t => new
                {
                    Id = t.Id,
                    DescriptionLabelName = t.DescriptionLabelName,
                    Size = t.Size.SizeName,
                    SizeId = t.SizeId
                })
                .Take(5);

            return await new Result()
                .SetDataAsync(descriptionLabel);
        }
        else
        {
            _logger.LogWarning("Invalid search term provided. Term: {Search}", search);

            return new Result();
        }
    }
}
