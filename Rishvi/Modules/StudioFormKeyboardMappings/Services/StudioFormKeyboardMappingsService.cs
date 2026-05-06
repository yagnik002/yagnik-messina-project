using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.StudioFormKeyboardMappings.Filters;
using Rishvi.Modules.StudioFormKeyboardMappings.ListOrders;
using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;
using Rishvi.Modules.StudioFormKeyboardMappings.Validators;
using Rishvi.Modules.StudioFormKeyboardMappings.Models;
using Rishvi.Modules.StudioFormKeyboardMappings.CacheManagers;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Services;

/// <summary>
/// Service responsible for managing studio form keyboard mappings
/// </summary>
public class StudioFormKeyboardMappingsService : IStudioFormKeyboardMappingsService
{
    private readonly IRepository<StudioFormKeyboardMapping> 
        _studioFormKeyboardMappingRepository;
    private readonly IRepository<StudioFormComponent> 
        _studioFromComponentRepository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    private readonly IAdminUserService _adminUserService;

    private readonly CreateStudioFormKeyboardMappingRequestValidator 
        _createStudioFormKeyboardMappingRequestValidator;
    private readonly UpdateStudioFormKeyboardMappingRequestValidator 
        _updateStudioFormKeyboardMappingRequestValidator;
    private readonly DeleteStudioFormKeyboardMappingRequestValidator 
        _deleteStudioFormKeyboardMappingRequestValidator;
    
    public StudioFormKeyboardMappingsService(
        IRepository<StudioFormKeyboardMapping> studioFormKeyboardMappingRepository,
        IRepository<StudioFormComponent> studioFromComponentRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAdminUserService adminUserService,
        CreateStudioFormKeyboardMappingRequestValidator createStudioFormKeyboardMappingRequestValidator,
        UpdateStudioFormKeyboardMappingRequestValidator updateStudioFormKeyboardMappingRequestValidator,
        DeleteStudioFormKeyboardMappingRequestValidator deletestudioformkeyboardmappingrequestvalidator)
    {
        _studioFormKeyboardMappingRepository = studioFormKeyboardMappingRepository;
        _studioFromComponentRepository = studioFromComponentRepository;
        _unitOfWork = unitOfWork;

        _mapper = mapper;

        _adminUserService = adminUserService;

        _createStudioFormKeyboardMappingRequestValidator = createStudioFormKeyboardMappingRequestValidator;
        _updateStudioFormKeyboardMappingRequestValidator = updateStudioFormKeyboardMappingRequestValidator;
        _deleteStudioFormKeyboardMappingRequestValidator = deletestudioformkeyboardmappingrequestvalidator;
    }
    
    /// <summary>
    /// Lists all StudioFormKeyboardMappings
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        StudioFormKeyboardMappingFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new StudioFormKeyboardMappingFilterDto();

        var query = _studioFormKeyboardMappingRepository
            .AsNoTracking()
            .Include(x => x.StudioFormComponent)
            .Select(t => new StudioFormKeyboardMappingListDto()
            {
                Id = t.Id,
                
                KeyCombination = t.KeyCombination,
                
                StudioFormComponentId = t.StudioFormComponentId,
                StudioFormComponentName = t.StudioFormComponent.StudioFormComponentName,
                HtmlId = t.StudioFormComponent.HtmlId,
                
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            });

        query = new StudioFormKeyboardMappingFilter(query, filter)
            .FilteredQuery();

        query = new StudioFormKeyboardMappingListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }


    /// <summary>
    /// Get StudioFormKeyboardMapping by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var entity = await _studioFormKeyboardMappingRepository
            .AsNoTracking()
            .Include(x => x.StudioFormComponent)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var studioFormKeyboardMappingDto = _mapper
            .Map<StudioFormKeyboardMappingGetByIdDto>(entity);
        
        studioFormKeyboardMappingDto.StudioFormComponentName = entity.StudioFormComponent.StudioFormComponentName;

        return await new Result()
            .SetDataAsync(studioFormKeyboardMappingDto);
    }


    /// <summary>
    /// Get all StudioFormKeyboardMappings
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllStudioFormKeyboardMappingsAsync()
    {
        var studioFormKeyboardMappings = await _studioFormKeyboardMappingRepository
            .AsNoTracking()
            .Include(w => w.StudioFormComponent)    
            .Select(t => new StudioFormKeyboardMappingListDto()
            {
                Id = t.Id,
                
                KeyCombination = t.KeyCombination,
                
                StudioFormComponentId = t.StudioFormComponentId,
                StudioFormComponentName = t.StudioFormComponent.StudioFormComponentName,
                HtmlId = t.StudioFormComponent.HtmlId,
                
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        var result = await new Result()
            .SetDataAsync(studioFormKeyboardMappings);

        return result;
    }

    /// <summary>
    /// Get all StudioFormKeyboardMappings
    /// </summary>
    public async Task<Result> GetAllStudioFormComponentsAsync()
    {
        var components = await _studioFromComponentRepository
            .AsNoTracking()
            .Select(t => new StudioFormComponentListDto
            {
                Id = t.Id,
                
                StudioFormComponentName = t.StudioFormComponentName,
                HtmlId = t.HtmlId,
                
                CreatedById = t.CreatedById,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        return await new Result()
            .SetDataAsync(components);
    }


    /// <summary>
    /// Creates a new StudioFormKeyboardMappings
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(
        CreateStudioFormKeyboardMappingRequest dto,
        IHeaderDictionary header)
    {
        var result = await _createStudioFormKeyboardMappingRequestValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }
        
        var studioFormComponent = await _studioFromComponentRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.StudioFormComponentId);
        
        if (studioFormComponent is null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var entity = _mapper.Map<StudioFormKeyboardMapping>(dto);
        entity.CreatedAt = DateTime.Now;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _studioFormKeyboardMappingRepository
            .AddAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing StudioFormKeyboardMappings
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(UpdateStudioFormKeyboardMappingRequest dto)
    {
        dto ??= new UpdateStudioFormKeyboardMappingRequest();

        var result = await _updateStudioFormKeyboardMappingRequestValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _studioFormKeyboardMappingRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity is null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }
        
        var studioFormComponent = await _studioFromComponentRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.StudioFormComponentId);
        
        if (studioFormComponent is null)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.Now;

        await _studioFormKeyboardMappingRepository
            .UpdateAsync(entity);

        await _unitOfWork
            .CommitAsync();

        await result
            .SetIdAsync(entity.Id);

        await result
            .SetSuccessAsync(Messages.RecordSaved);

        return result;
    }


    /// <summary>
    /// Deletes StudioFormKeyboardMappings
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        try
        {
            if (dto is null || dto.Ids.Count == 0)
            {
                return await new Result()
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            var result = await _deleteStudioFormKeyboardMappingRequestValidator
                .ValidateResultAsync(dto.Ids);

            if (!result.Success)
            {
                return result;
            }

            foreach (var id in dto.Ids)
            {
                await _studioFormKeyboardMappingRepository
                    .DeleteAsync(id);
            }

            await _unitOfWork
                .CommitAsync();

            ClearCache();

            return await new Result()
                .SetData(true)
                .SetSuccessAsync("Total " + dto.Ids.Count + " record(s) has been deleted.");

        }
        catch (Exception ex)
        {
            return await new Result()
                .SetErrorAsync(ex.Message);
        }
    }
    
    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        StudioFormKeyboardMappingCacheManager.ClearCache();
    }
}
