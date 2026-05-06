using Rishvi.Modules.ConditionComments.Models;
using Rishvi.Modules.ConditionComments.Validators;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DescriptionLabels.Models;
using Rishvi.Modules.DescriptionLabels.Validators;
using Rishvi.Modules.StudioForms.CacheManagers;
using Rishvi.Modules.StudioForms.Filters;
using Rishvi.Modules.StudioForms.ListOrders;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.StudioForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Validators;

using System.Data.Common;
using System.Globalization;

using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Notes.Validators;
using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Services;

/// <summary>
/// Service for handling studio forms.
/// </summary>
public class StudioFormService : IStudioFormService
{
    private readonly IRepository<StudioForm> _studioFormRepository;
    private readonly IRepository<StudioFormCategoryOptionDetail> _studioFormCategoryOptionDetailRepository;
    private readonly IRepository<StudioInUse> _studioInUseRepository;
    private readonly IRepository<StudioManagementTime> _studioManagementRepository;
    private readonly IRepository<StudioFormAssignedUser> _studioFormAssignedRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly StudioFormCreateValidator _studioFormCreateValidator;
    private readonly StudioFormEditValidator _studioFormEditValidator;
    private readonly StudioFormDeleteValidator _studioFormDeleteValidator;
    private readonly StudioFormAssignUserValidator _studioFormAssignUserValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly IRepository<DescriptionLabel> _descriptionLabelRepository;
    private readonly IRepository<ConditionComment> _conditionCommentRepository;
    private readonly IRepository<Rishvi.Modules.Notes.Models.Notes> _notesRepository;
    private readonly IRepository<Rishvi.Modules.Tags.Models.Tags> _tagsRepository;
    private SqlContext _context { get; }
    public StudioFormService(
        IRepository<Rishvi.Modules.Notes.Models.Notes> notesRepository,
        IRepository<ConditionComment> conditionCommentRepository,
        IRepository<StudioForm> studioFormRepository,
        IRepository<StudioFormCategoryOptionDetail> studioFormCategoryOptionDetailRepository,
        IRepository<StudioInUse> studioInUseRepository,
        IRepository<StudioManagementTime> studioManagementRepository,
        IRepository<StudioFormAssignedUser> studioFormAssignedRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        StudioFormCreateValidator studioFormCreateValidator,
        StudioFormEditValidator studioFormEditValidator,
        StudioFormDeleteValidator studioFormDeleteValidator,
        StudioFormAssignUserValidator studioFormAssignUserValidator,
        IAdminUserService adminUserService,
        IRepository<Rishvi.Modules.Tags.Models.Tags> tagsRepository,
        SqlContext context, IRepository<DescriptionLabel> descriptionLabelRepository)
    {
        _tagsRepository = tagsRepository;
        _studioFormRepository = studioFormRepository;
        _studioFormCategoryOptionDetailRepository = studioFormCategoryOptionDetailRepository;
        _studioInUseRepository = studioInUseRepository;
        _studioManagementRepository = studioManagementRepository;
        _studioFormAssignedRepository = studioFormAssignedRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _studioFormCreateValidator = studioFormCreateValidator;
        _studioFormEditValidator = studioFormEditValidator;
        _studioFormDeleteValidator = studioFormDeleteValidator;
        _studioFormAssignUserValidator = studioFormAssignUserValidator;
        _adminUserService = adminUserService;
        _context = context;
        _descriptionLabelRepository = descriptionLabelRepository;
        _conditionCommentRepository = conditionCommentRepository;
        _notesRepository = notesRepository;
    }

    /// <summary>
    /// Get studio form group by filter.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetStudioFormGroupByAsync(StudioFormGroupByFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new StudioFormGroupByFilterDto();
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var mappedUsers = await _adminUserService.GetMappedUsersAsync(loggedInUserId);

        var query = _studioFormRepository.AsNoTracking()
            .Include(i => i.Studio)
            .Include(i => i.User)
            .Where(w => (isAdministrator || mappedUsers.Contains(w.CreatedById)) && w.TagsIds.Contains(dto.TagsId.ToString()) && !w.IsDelete && w.IsArchive == dto.IsArchive)
            .GroupBy(g => new
            {
                g.StudioId,
                g.Studio.BrandName,
                g.UserId,
                g.User.Name,
                g.CreatedAt.Date,
            })
            .Select(s => new StudioFormGroupByListDto()
            {
                StudioId = s.Key.StudioId,
                StudioName = s.Key.BrandName,
                UserId = s.Key.UserId,
                UserName = s.Key.Name,
                CreatedAt = s.Key.Date,
                NoOfItems = s.Count(),
                NoOfItemsImportedToLinnworks = s.Count(c => c.IsSkuImportedToLinnworks),
                NoOfItemsWithBinRackAssigned = s.Count(c => c.SkuBinRack != null),
            });

        query = new StudioFormGroupByFilter(query, filter).FilteredQuery();
        query = new StudioFormGroupByListOrder(query, filter).OrderByQuery();


        var result = await new Result().SetPagingAsync(filter, query.Count());

        result.Data = query.ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        foreach (var d in result.Data)
        {
            Guid id = d.StudioId;
            string date = d.CreatedAt.ToString("dd-MM-yyyy");
            DateTime _date = DateTime.ParseExact(date, "dd-MM-yyyy", CultureInfo.InvariantCulture).Date;
            List<StudioForm> studios = _studioFormRepository.AsNoTracking().Where(w => w.StudioId == id && w.CreatedAt.Date == _date).ToList();
            List<string> tags = new List<string>();
            if (studios.Count != 0)
            {

                foreach (var stu in studios)
                {
                    if (string.IsNullOrEmpty(stu.TagsIds))
                        continue;
                    var records = stu.TagsIds.Split(',');

                    foreach (string rec in records)
                    {
                        var tage = _tagsRepository.AsNoTracking().FirstOrDefault(x => x.Id == new Guid(rec));
                        if (tage != null)
                        {
                            tags.Add(tage.TagsName);

                        }
                    }
                }
            }
            if (tags.Count != 0)
            {
                tags = tags.Distinct().ToList();
                d.Tags = string.Join(",", tags);
            }

        }

        return await Task.FromResult(result);
    }

    /// <summary>
    /// List studio forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(StudioFormFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new StudioFormFilterDto();
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var mappedUsers = await _adminUserService.GetMappedUsersAsync(loggedInUserId);
        var query = _studioFormRepository.AsNoTracking()
            .Where(w => (isAdministrator || (mappedUsers.Contains(w.CreatedById))) && !w.IsDelete && w.IsArchive == dto.IsArchive);

        query = new StudioFormFilter(query, filter).FilteredQuery();
        query = new StudioFormListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new StudioFormListDto()
        {
            Id = s.Id,
            StudioName = s.Studio.BrandName,
            UserName = s.User.Name,
            SKU = s.SKU,
            Quantity = s.Quantity,
            ConsignmentId = s.ConsignmentId,
            UPC = s.UPC,
            GenderText = s.Gender.BrandName,
            GenderId = s.GenderId,
            ConditionName = s.Condition.BrandName,
            CategoryName = s.Category.BrandName,
            CreatedAt = s.CreatedAt,
            IsSkuImportedToLinnworks = s.IsSkuImportedToLinnworks,
            SkuBinRack = s.SkuBinRack,
        });

        var result = await new Result().SetPagingAsync(filter, data.Count());

        result.Data = data.ToPaged(result.Paging.Page, result.Paging.Size).ToList();


        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get previous and next studio forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetPreviousNextStudioForms(StudioFormFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new StudioFormFilterDto();
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);
        var mappedUsers = await _adminUserService.GetMappedUsersAsync(loggedInUserId);
        var query = _studioFormRepository.AsNoTracking()
            .Where(w => (isAdministrator || (mappedUsers.Contains(w.CreatedById))) && !w.IsDelete);

        query = new StudioFormFilter(query, filter).FilteredQuery();
        query = new StudioFormListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => s.Id).ToList();

        var result = await new Result().SetSuccessAsync();

        result.Data = data;

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete studio forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _studioFormDeleteValidator.ValidateResultAsync(dto?.Ids);
        if (!result.Success) return result;

        foreach (var id in dto.Ids)
        {
            var entity = _studioFormRepository.AsNoTracking().Where(w => w.Id == id).FirstOrDefault();
            entity.IsDelete = true;
            await _studioFormRepository.UpdateAsync(entity);

        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result().SetSuccessAsync(Messages.RecordDelete, dto.Ids.Count);
    }

    /// <summary>
    /// Create a new studio form.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(StudioFormCreateDto dto, IHeaderDictionary header)
    {
        var result = await _studioFormCreateValidator.ValidateResultAsync(dto);
        if (!result.Success) return result;

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);

        var isOtherUserUsedStudioForm = _studioInUseRepository.AsNoTracking().Any(a => a.StudioId == dto.StudioId && a.CreatedById != loggedInUserId);

        if (isOtherUserUsedStudioForm)
        {
            return await new Result().SetErrorAsync("This Studio Form is already under use by other user.");
        }

        var entity = _mapper.Map<StudioForm>(dto);
        entity.IsActive = true;
        entity.CreatedById = loggedInUserId;

        await _studioFormRepository.AddAsync(entity);

        await _unitOfWork.CommitAsync();

        foreach (var item in dto.CategoryOptions)
        {
            var studioCategoryOption = new StudioFormCategoryOptionDetail()
            {
                StudioFormId = entity.Id,
                CategoryOptionId = item.CategoryOptionId,
                CategoryOptionValue = item.CategoryOptionValue,
                CreatedById = loggedInUserId
            };

            await _studioFormCategoryOptionDetailRepository.AddAsync(studioCategoryOption);
        }

        await _unitOfWork.CommitAsync();

        var studioInUse = _studioInUseRepository.AsNoTracking().FirstOrDefault(a => a.StudioId == entity.StudioId);

        if (studioInUse != null)
        {
            await _studioInUseRepository.DeleteAsync(studioInUse.Id);

            await _unitOfWork.CommitAsync();
        }

        var studioTimeEntity = new StudioManagementTime()
        {
            StudioFormId = entity.Id,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            CreatedById = loggedInUserId
        };

        await _studioManagementRepository.AddAsync(studioTimeEntity);

        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get studio form by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var studioFormEditDto = new StudioFormEditDto();

        if (id == Guid.Empty)
        {
            return await new Result().SetDataAsync(studioFormEditDto);
        }

        var entity = await _studioFormRepository.AsNoTracking()
            .Include(i => i.DescriptionLabels)
            .Include(i => i.ConditionComments)
            .Include(i => i.Note)
            .FirstOrDefaultAsync(s => s.Id == id);

        studioFormEditDto = _mapper.Map<StudioFormEditDto>(entity);

        studioFormEditDto.KeyValueForDescription = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(studioFormEditDto.DescriptionLabelIds))
        {
            var data = studioFormEditDto.DescriptionLabelIds.Split(',');

            foreach (var d in data)
            {
                var desc = _descriptionLabelRepository.GetById(new Guid(d));
                if (desc != null)
                {
                    studioFormEditDto.KeyValueForDescription.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(desc.Id),
                        Value = Convert.ToString(desc.DescriptionLabelName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(studioFormEditDto.DescriptionLabel))
        {
            var result = studioFormEditDto.DescriptionLabel.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                studioFormEditDto.KeyValueForDescription.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            studioFormEditDto.DescriptionLabel = string.Empty;
        }

        studioFormEditDto.KeyValueForConditionComment = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(studioFormEditDto.ConditionCommentIds))
        {
            var data = studioFormEditDto.ConditionCommentIds.Split(',');

            foreach (var d in data)
            {
                var comments = _conditionCommentRepository.GetById(new Guid(d));
                if (comments != null)
                {
                    studioFormEditDto.KeyValueForConditionComment.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(comments.Id),
                        Value = Convert.ToString(comments.ConditionCommentName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(studioFormEditDto.ConditionComment))
        {
            var result = studioFormEditDto.ConditionComment.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                studioFormEditDto.KeyValueForConditionComment.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;

            }

            studioFormEditDto.ConditionComment = string.Empty;
        }
        studioFormEditDto.KeyValueForNotes = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(studioFormEditDto.NotesIds))
        {
            var data = studioFormEditDto.NotesIds.Split(',');

            foreach (var d in data)
            {
                var note = _notesRepository.GetById(new Guid(d));
                if (note != null)
                {
                    studioFormEditDto.KeyValueForNotes.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(note.Id),
                        Value = Convert.ToString(note.NoteName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(studioFormEditDto.Notes))
        {
            var result = studioFormEditDto.Notes.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                studioFormEditDto.KeyValueForNotes.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            studioFormEditDto.Notes = string.Empty;
        }

        studioFormEditDto.KeyValueForTags = new List<KeyValueDto>();
        if (!string.IsNullOrEmpty(studioFormEditDto.TagsIds))
        {
            var data = studioFormEditDto.TagsIds.Split(',');

            foreach (var d in data)
            {
                var tage = _tagsRepository.GetById(new Guid(d));
                if (tage != null)
                {
                    studioFormEditDto.KeyValueForTags.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(tage.Id),
                        Value = Convert.ToString(tage.TagsName)

                    });
                }
            }
        }

        if (!string.IsNullOrEmpty(studioFormEditDto.Tag))
        {
            var result = studioFormEditDto.Tag.Split('|');
            int i = 0;
            foreach (var data in result)
            {
                studioFormEditDto.KeyValueForTags.Add(new KeyValueDto
                {
                    Key = Convert.ToString(i),
                    Value = Convert.ToString(data)
                });
                i++;
            }

            studioFormEditDto.Tag = string.Empty;
        }
        studioFormEditDto.CategoryOptions = new List<StudioFormCategoryOptionEditDto>();
        var categoryOptions = _studioFormCategoryOptionDetailRepository.AsNoTracking()
            .Include(i => i.CategoryOption)
            .Where(w => w.StudioFormId == studioFormEditDto.Id).ToList();

        if (categoryOptions.Count != 0)
        {
            foreach (var item in categoryOptions)
            {
                var studioCategoryOption = new StudioFormCategoryOptionEditDto()
                {
                    Id = item.Id,
                    CategoryOptionId = item.CategoryOptionId,
                    CategoryOptionName = item.CategoryOption.CategoryOptionName,
                    CategoryOptionValue = item.CategoryOptionValue
                };

                studioFormEditDto.CategoryOptions.Add(studioCategoryOption);
            }
        }

        return await new Result().SetDataAsync(studioFormEditDto);
    }

    /// <summary>
    /// Edit a studio form.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(StudioFormEditDto dto, IHeaderDictionary header)
    {
        dto ??= new StudioFormEditDto();

        var result = await _studioFormEditValidator.ValidateResultAsync(dto);
        if (!result.Success)
        {
            return result;
        }

        var entity = await _studioFormRepository.AsNoTracking().FirstAsync(s => s.Id == dto.Id);
        _mapper.Map(dto, entity);

        await _studioFormRepository.UpdateAsync(entity);

        await _unitOfWork.CommitAsync();

        var Ids = _studioFormCategoryOptionDetailRepository.AsNoTracking().Where(s => s.StudioFormId == dto.Id).Select(s => s.Id).ToList();
        foreach (var id in Ids)
        {
            await _studioFormCategoryOptionDetailRepository.DeleteAsync(id);
        }

        await _unitOfWork.CommitAsync();

        foreach (var item in dto.CategoryOptions)
        {
            var studioCategoryOption = new StudioFormCategoryOptionDetail()
            {
                StudioFormId = dto.Id,
                CategoryOptionId = item.CategoryOptionId,
                CategoryOptionValue = item.CategoryOptionValue,
                CreatedById = DeserializeToken.GetLoggedInUserId(header)
            };

            await _studioFormCategoryOptionDetailRepository.AddAsync(studioCategoryOption);
        }

        await _unitOfWork.CommitAsync();

        var studioTimeEntity = new StudioManagementTime()
        {
            StudioFormId = entity.Id,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            CreatedById = DeserializeToken.GetLoggedInUserId(header)
        };

        await _studioManagementRepository.AddAsync(studioTimeEntity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Clears the cache.
    /// </summary>
    private static void ClearCache()
    {
        StudioFormCacheManager.ClearCache();
    }

    /// <summary>
    /// Imports studio forms from a list.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportStudioFormAsync(List<StudioFormImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var studioFormList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context.LoadStoredProc("sp_InsertStudioForm")
                .WithSqlParam("json", JsonConvert.SerializeObject(studioFormList));
            var insertresult = await DbHelper.ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                return await new Result().SetErrorAsync(insertresult[0].ErrorMessage);
            }

            i = i + 2000;
        }

        return await new Result().SetSuccessAsync("Data has been imported successfully.");
    }

    /// <summary>
    /// Recovers a list of studio forms.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> RecoverStudioFormsListAsync(Guid userId, Guid studioId, string date, IHeaderDictionary header)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var data = _studioFormRepository.AsNoTracking()
            .Where(w => w.UserId == userId && w.StudioId == studioId
                                           && w.CreatedAt.Date == _date && w.IsDelete).ToList();

        foreach (var item in data)
        {
            item.IsDelete = false;
            await _studioFormRepository.UpdateAsync(item);
        }
        await _unitOfWork.CommitAsync();


        return await new Result().SetSuccessAsync("Data is recovered successfully.");
    }

    /// <summary>
    /// Deletes a list of studio forms.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> DeleteStudioFormsGroupListAsync(Guid userId, Guid studioId, string date, IHeaderDictionary header)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var data = _studioFormRepository.AsNoTracking()
            .Where(w => w.UserId == userId && w.StudioId == studioId && w.CreatedAt.Date == _date).ToList();

        foreach (var item in data)
        {
            item.IsDelete = true;
            await _studioFormRepository.UpdateAsync(item);
        }
        await _unitOfWork.CommitAsync();
        return await new Result().SetSuccessAsync("Group is deleted successfully");
    }

    /// <summary>
    /// Archives a list of studio forms.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ArchiveAsync(IdsDtoWithFlag dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result().SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _studioFormDeleteValidator.ValidateResultAsync(dto?.Ids);
        if (!result.Success) return result;

        foreach (var id in dto.Ids)
        {
            var entity = _studioFormRepository.AsNoTracking().FirstOrDefault(w => w.Id == id);
            if (entity != null)
            {
                entity.IsArchive = dto.IsArchive;
                entity.ArchiveDate = dto.IsArchive ? DateTime.UtcNow : null;
                await _studioFormRepository.UpdateAsync(entity);
            }
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result().SetSuccessAsync(Messages.RecordArchive, dto.Ids.Count);
    }

    /// <summary>
    /// Saves the studio form assigned users.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> SaveStudioFormAssignUsers(List<StudioFormAssignUserDto> dto, IHeaderDictionary header)
    {

        if (dto.Any(m => m.AssignedUserId.HasValue))
        {
            foreach (var item in dto)
            {
                var result = await _studioFormAssignUserValidator.ValidateResultAsync(item);
                if (!result.Success) return result;
            }
        }

        var studioFormData = dto.FirstOrDefault(); //since each save will have same studioid and createdate hence we select first item only
        var entities = _studioFormAssignedRepository.AsNoTracking().Where(m => m.StudioId == studioFormData.StudioId && m.StudioCreateDate == studioFormData.StudioCreateDate).ToList();
        foreach (var item in entities)
        {
            await _studioFormAssignedRepository.DeleteAsync(item.Id);
        }

        if (dto.Any(m => m.AssignedUserId.HasValue))
        {
            var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
            foreach (var item in dto)
            {
                StudioFormAssignedUser studioFormAssignedUser = new StudioFormAssignedUser
                {
                    StudioId = item.StudioId,
                    StudioCreateDate = item.StudioCreateDate,
                    CreatedAt = DateTime.Now,
                    AssignedUserId = item.AssignedUserId.Value,
                    CreatedById = loggedInUserId
                };

                _studioFormAssignedRepository.Add(studioFormAssignedUser);
            }
        }

        await _unitOfWork.CommitAsync();
        return await new Result().SetSuccessAsync(Messages.RecordSaved, dto.Count);
    }

    /// <summary>
    /// Gets the studio form assigned users.
    /// </summary>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public async Task<Result> GetStudioFormAssignUsers(Guid studioId, DateTime date)
    {
        var studioFormAssignUsers = new List<StudioFormAssignUserDto>();

        if (studioId == Guid.Empty)
        {
            return await new Result().SetDataAsync(studioFormAssignUsers);
        }

        var data = _studioFormAssignedRepository.AsNoTracking().Where(m => m.StudioId == studioId && m.StudioCreateDate == date).ToList();
        List<StudioFormAssignUserDto> result = new();
        foreach (var item in data)
        {
            StudioFormAssignUserDto studioFormAssignUserDto = new()
            {
                AssignedUserId = item.AssignedUserId,
                StudioCreateDate = item.StudioCreateDate,
                StudioId = item.StudioId
            };
            result.Add(studioFormAssignUserDto);
        }
        return await new Result().SetDataAsync(result);
    }

    /// <summary>
    /// Archives a group of studio forms.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="isArchive"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ArchiveStudioFormsGroupListAsync(Guid userId, Guid studioId, string date, bool isArchive, IHeaderDictionary header)
    {

        DateTime _date = DateTime.ParseExact(date, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        var data = _studioFormRepository.AsNoTracking()
            .Where(w => w.UserId == userId && w.StudioId == studioId && w.CreatedAt.Date == _date).ToList();

        foreach (var item in data)
        {
            item.IsArchive = isArchive;
            item.ArchiveDate = isArchive ? DateTime.UtcNow : null;
            await _studioFormRepository.UpdateAsync(item);
        }
        await _unitOfWork.CommitAsync();
        return await new Result().SetSuccessAsync("Group is archived successfully");
    }

    /// <summary>
    /// Gets the tags by studio.
    /// </summary>
    /// <param name="studioid"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public async Task<Result> GetTagsByStudio(Guid studioid, DateTime date)
    {
        List<KeyValueDto> tags = new List<KeyValueDto>();
        var dbform = _studioFormRepository.AsNoTracking().Where(w => w.StudioId == studioid && w.CreatedAt.Date == date).ToList();

        if (dbform != null && dbform.Count != 0)
        {

            foreach (var stu in dbform)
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
    /// Updates the tags for a studio form.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> UpdateTagsAsync(DatabaseFormTagsDto dto)
    {

        var dbforms = _studioFormRepository.AsNoTracking().Where(w => w.StudioId == dto.StudioId && w.CreatedAt.Date == dto.CreateedAtDate).ToList();

        if (dbforms != null && dbforms.Count != 0)
        {

            foreach (var dbform in dbforms)
            {
                dbform.TagsIds = dto.TagsIdsForUpdate;
                await _studioFormRepository.UpdateAsync(dbform);
            }
        }
        await _unitOfWork.CommitAsync();
        ClearCache();

        return await new Result().SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Get studio form user ID, studio ID, and date by SKU.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    public async Task<Result> GetStudioFormUserIdStudioIdAndDateBySkuAsync(
        string sku)
    {
        var studioForm = await _studioFormRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SKU.ToLower() == sku.ToLower() && !x.IsDelete);

        var studioFormDto = _mapper.Map<GetStudioFormUserIdStudioIdAndDateDto>(studioForm);

        var result = await new Result()
            .SetDataAsync(studioFormDto);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get studio form ID by SKU.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    public async Task<Result> GetStudioFormIdBySkuAsync(
        string sku)
    {
        var studioForm = await _studioFormRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SKU.ToLower() == sku.ToLower() && !x.IsDelete);

        var studioFormDto = _mapper.Map<GetStudioFormIdDto>(studioForm);

        var result = await new Result()
            .SetDataAsync(studioFormDto);

        return await Task.FromResult(result);
    }
}
