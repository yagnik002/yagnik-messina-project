using Rishvi.Modules.Users.CacheManagers;
using Rishvi.Modules.Users.Filters;
using Rishvi.Modules.Users.ListOrders;
using Rishvi.Modules.Users.Models;
using Rishvi.Modules.Users.Models.DTOs;
using Rishvi.Modules.Users.Validators;

namespace Rishvi.Modules.Users.Services;

/// <summary>
/// Service for handling User Admin operations
/// </summary>
public class UserAdminService : IUserAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<User> _userRepository;
    private readonly IMapper _mapper;
    private readonly UserAdminCreateValidator _userAdminCreateValidator;
    private readonly UserAdminEditValidator _userAdminEditValidator;
    private readonly UserAdminActiveValidator _userAdminActiveValidator;
    private readonly UserAdminDeleteValidator _userAdminDeleteValidator;
    private readonly UserAdminEmailValidator _userAdminEmailValidator;

    public UserAdminService(IRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        UserAdminCreateValidator userAdminCreateValidator,
        UserAdminEditValidator userAdminEditValidator,
        UserAdminActiveValidator userAdminActiveValidator,
        UserAdminDeleteValidator userAdminDeleteValidator,
        UserAdminEmailValidator userAdminEmailValidator)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userAdminCreateValidator = userAdminCreateValidator;
        _userAdminEditValidator = userAdminEditValidator;
        _userAdminActiveValidator = userAdminActiveValidator;
        _userAdminDeleteValidator = userAdminDeleteValidator;
        _userAdminEmailValidator = userAdminEmailValidator;
    }

    /// <summary>
    /// Lists the User Admins
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(UserAdminFilterDto dto)
    {
        var filter = dto ?? new UserAdminFilterDto();

        var query = _userRepository
            .AsNoTracking()
            .Where(w => !w.IsDeleted)
            .Select(t => new UserAdminListDto
            {
                UserId = t.UserId,
                Firstname = t.Firstname,
                Lastname = t.Lastname,
                Username = t.Username,
                EmailAddress = t.EmailAddress,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                IsDeleted = t.IsDeleted,
                IsActive = t.IsActive,
                Company = t.Company,
                LinnworksId = t.LinnworksId,
                LinnworksApplicationToken = t.LinnworksApplicationToken,
                LinnworksUserToken = t.LinnworksUserToken,
                LinnworksServerUrl = t.LinnworksServerUrl
            });

        query = new UserAdminFilter(query, filter).FilteredQuery();
        query = new UserAdminListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get User Admin by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var userAdminEditDto = new UserAdminEditDto();

        if (id == Guid.Empty)
            return await new Result().SetDataAsync(userAdminEditDto);

        var entity = await _userRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == id);

        userAdminEditDto = _mapper.Map<UserAdminEditDto>(entity);
        return await new Result().SetDataAsync(userAdminEditDto);
    }

    /// <summary>
    /// Create User Admin
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(UserAdminCreateDto dto)
    {
        var result = await _userAdminCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<User>(dto);
        entity.IsDeleted = false;
        entity.IsActive = true;
        entity.CreatedAt = DateTime.UtcNow;

        await _userRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        ClearCache();

        await result.SetIdAsync(entity.UserId);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Edit User Admin
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(UserAdminEditDto dto)
    {
        dto ??= new UserAdminEditDto();

        var result = await _userAdminEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = await _userRepository
            .AsNoTracking()
            .FirstAsync(s => s.UserId == dto.UserId);

        var isDeleted = entity.IsDeleted;

        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        entity.IsDeleted = isDeleted;

        await _userRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        ClearCache();

        await result.SetIdAsync(entity.UserId);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Activate User Admin
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ActiveAsync(IdsDto dto)
    {
        var result = await _userAdminActiveValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
            return result;

        var query = _userRepository
            .AsNoTracking()
            .Where(q => dto.Ids.Contains(q.UserId));

        foreach (var entity in query)
        {
            entity.IsActive = true;
            await _userRepository.UpdateAsync(entity);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordActivate, await query.CountAsync());
    }

    /// <summary>
    /// Inactivate User Admin
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> InActiveAsync(IdsDto dto)
    {
        var result = await _userAdminActiveValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
            return result;

        var query = _userRepository
            .AsNoTracking()
            .Where(q => dto.Ids.Contains(q.UserId));

        foreach (var entity in query)
        {
            entity.IsActive = false;
            await _userRepository.UpdateAsync(entity);
        }

        await _unitOfWork.CommitAsync();
        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordActivate, await query.CountAsync());
    }

    /// <summary>
    /// Delete User Admin
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);

        var result = await _userAdminDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
            return result;

        int i = 0;
        foreach (var id in dto.Ids)
        {
            var entity = await _userRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.UserId == id && !s.IsDeleted);

            if (entity != null)
            {
                entity.IsDeleted = true;
                entity.Username = entity.Username + '~' + entity.UserId.ToString();
                entity.EmailAddress = entity.EmailAddress + '~' + entity.UserId.ToString();
                await _userRepository.UpdateAsync(entity);
                i++;
            }
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordDelete, i);
    }

    /// <summary>
    /// Get Klaviyo Email and Token by Email Address
    /// </summary>
    /// <param name="emailAddress"></param>
    /// <returns></returns>
    public async Task<Result> GetKlaviyoEmailAndTokenByEmailIdAsync(string emailAddress)
    {
        var userAdminEmailDto = new UserAdminEmailDto();

        if (string.IsNullOrEmpty(emailAddress))
            return await new Result().SetDataAsync(userAdminEmailDto);

        var entity = await _userRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.EmailAddress == emailAddress);

        if (entity == null)
            return await new Result()
                .SetErrorAsync("Invalid Email Address");

        userAdminEmailDto = _mapper.Map<UserAdminEmailDto>(entity);
        return await new Result().SetDataAsync(userAdminEmailDto);
    }

    /// <summary>
    /// Update Klaviyo Email and Token by Email Address
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> UpdateKlaviyoEmailAndTokenByEmailIdAsync(UserAdminEmailDto dto)
    {
        dto ??= new UserAdminEmailDto();

        var result = await _userAdminEmailValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = await _userRepository
            .AsNoTracking()
            .FirstAsync(s => s.EmailAddress == dto.EmailAddress);

        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        ClearCache();

        await result.SetDataAsync(entity.EmailAddress);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Clear Cache
    /// </summary>
    private static void ClearCache()
    {
        UserAdminCacheManager.ClearCache();
    }

}
