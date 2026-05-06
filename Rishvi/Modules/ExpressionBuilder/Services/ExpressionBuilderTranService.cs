using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ExpressionBuilder.CacheManagers;
using Rishvi.Modules.ExpressionBuilder.Filters;
using Rishvi.Modules.ExpressionBuilder.ListOrders;
using Rishvi.Modules.ExpressionBuilder.Models;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression builder transactions
/// </summary>
public class ExpressionBuilderTranService : IExpressionBuilderTranAdminService
{
    private readonly IRepository<ExpressionBuilderTran> _expressionBuilderTranRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAdminUserService _adminUserService;

    public ExpressionBuilderTranService(
        IRepository<ExpressionBuilderTran> expressionBuilderTranRepository,
        IUnitOfWork unitOfWork,
        IAdminUserService adminUserService)
    {
        _expressionBuilderTranRepository = expressionBuilderTranRepository;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
    }

    /// <summary>
    /// List all expression builder transactions
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(ExpressionBuilderTranFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ExpressionBuilderTranFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _expressionBuilderTranRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ExpressionBuilderTranListDto
            {
                Id = t.Id,
                ExpressionBuilderId = t.ExpressionBuilderId,
                ExpressionBuilderExpressionValue = t.ExpressionBuilder.ExpressionValue,
                ExpressionForApplicableFieldId = t.ExpressionForApplicableFieldId,
                ExpressionForApplicableFieldName = t.ExpressionForApplicableField.Name,
                ExpressionForApplicableFieldValue = t.ExpressionForApplicableFieldValue,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
                OptionValue = t.OptionValue,
            });

        query = new ExpressionBuilderTranFilter(query, filter)
            .FilteredQuery();
        query = new ExpressionBuilderTranListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete expression builder transactions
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

            foreach (var id in dto.Ids)
            {
                await _expressionBuilderTranRepository.DeleteAsync(id);
            }

            await _unitOfWork.CommitAsync();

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
        ExpressionBuilderTranCacheManager.ClearCache();
    }
}
